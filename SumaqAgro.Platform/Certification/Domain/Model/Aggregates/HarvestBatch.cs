using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Certification.Domain.Model.Events;
using SumaqAgro.Platform.Certification.Domain.Model.Entities;
using SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Certification.Domain.Model.Aggregates;

public sealed class HarvestBatch : AggregateRoot
{
    private HarvestBatch() { }
    public HarvestBatch(string batchCode,long cooperativeId,long memberId,long plotId,string cropType,DateOnly harvestedOn,DateTimeOffset registeredAt)
    {
        if(string.IsNullOrWhiteSpace(batchCode) || batchCode.Trim().Length > 40) throw new ArgumentException("Invalid batch code.");
        if(cooperativeId <= 0 || memberId <= 0 || plotId <= 0) throw new ArgumentException("Identifiers must be positive.");
        if(!Enum.TryParse<CropType>(cropType,out var type) || !Enum.IsDefined(type) || type.ToString() != cropType) throw new ArgumentException("Invalid crop type.");
        BatchCode=batchCode.Trim(); CooperativeId=cooperativeId; MemberId=memberId; PlotId=plotId;
        CropType=type.ToString(); HarvestedOn=harvestedOn; RegisteredAt=registeredAt.ToUniversalTime();
    }
    public long Id { get; private set; }
    public string BatchCode { get; private set; } = "";
    public long CooperativeId { get; private set; }
    public long MemberId { get; private set; }
    public long PlotId { get; private set; }
    public string CropType { get; private set; } = "";
    public DateOnly HarvestedOn { get; private set; }
    public DateTimeOffset RegisteredAt { get; private set; }
    public string Status { get; private set; } = "PENDING";
    public decimal? NetWeightKg { get; private set; }
    public string? SampleIdentifier { get; private set; }
    public decimal? SampleWeightKg { get; private set; }
    public HarvestSample? RepresentativeSample =>
        SampleIdentifier is { } identifier && SampleWeightKg is { } weight
            ? new HarvestSample(identifier, weight)
            : null;
    public decimal? FirstCaliberPercentage { get; private set; }
    public decimal? SecondCaliberPercentage { get; private set; }
    public decimal? ThirdCaliberPercentage { get; private set; }
    public decimal? PestDamagePercentage { get; private set; }
    public decimal? CoffeeCuppingScore { get; private set; }
    public bool CoffeeFermentDefect { get; private set; }
    public decimal? QualityScore { get; private set; }
    public string? QualityCategory { get; private set; }

    public void Weigh(decimal gross, decimal tare)
    {
        Require(Status == "PENDING" && NetWeightKg is null, "Only a pending, unweighed batch can be weighed.");
        Require(tare >= 0 && gross > tare, "Net weight must be positive and tare cannot be negative.");
        NetWeightKg = gross - tare;
        AddDomainEvent(new DeliveredBatchWeighedEvent(Id,PlotId,NetWeightKg.Value));
    }

    public void Sample(string identifier, decimal weight)
    {
        Require(Status == "PENDING" && NetWeightKg is not null && SampleIdentifier is null,
            "The batch must be pending, weighed and without a sample.");
        Require(weight > 0 && weight <= NetWeightKg && (CropType != "SPECIALTY_COFFEE" || weight >= 1),
            "Sample weight is outside the allowed range.");
        var sample = new HarvestSample(identifier, weight);
        SampleIdentifier = sample.Identifier;
        SampleWeightKg = sample.WeightKg;
    }

    public void GradePotato(PotatoCaliberDistribution distribution)
    {
        Require(Status == "PENDING" && SampleIdentifier is not null && CropType == "ANDEAN_POTATO",
            "Potato grading requires a pending, sampled potato batch.");
        Require(distribution.HasValidTotal, "Potato caliber shares must add up to 100.");
        FirstCaliberPercentage = distribution.First;
        SecondCaliberPercentage = distribution.Second;
        ThirdCaliberPercentage = distribution.Third;
        PestDamagePercentage = distribution.Damage;
        Status = "GRADED";
        AddDomainEvent(new BatchGradedEvent(Id,CropType));
    }

    public void CupCoffee(CoffeeCuppingScores scores, bool fermentDefect)
    {
        Require(Status == "PENDING" && SampleIdentifier is not null && CropType == "SPECIALTY_COFFEE",
            "Cupping requires a pending, sampled coffee batch.");
        ArgumentNullException.ThrowIfNull(scores);
        CoffeeCuppingScore = scores.TotalScore.Value;
        CoffeeFermentDefect = fermentDefect;
        Status = "GRADED";
        AddDomainEvent(new BatchGradedEvent(Id,CropType));
    }

    public void AssignQualityScore(decimal score,string category)
    {
        Require(Status == "GRADED" && QualityCategory is null,"Quality score requires an unscored graded batch.");
        _=new Percentage(score);
        if(!Enum.TryParse<QualityCategory>(category,out var parsed) || !Enum.IsDefined(parsed) || parsed.ToString() != category) throw new ArgumentException("Invalid category.");
        if(CropType == "ANDEAN_POTATO")
        {
            if(FirstCaliberPercentage is null || parsed is not (ValueObjects.QualityCategory.PREMIUM_GOLD or ValueObjects.QualityCategory.STANDARD or ValueObjects.QualityCategory.B_GRADE_REQUIRES_SORTING)) throw new ArgumentException("Invalid potato category.");
            if(PestDamagePercentage > 15 && category != "B_GRADE_REQUIRES_SORTING") throw new ArgumentException("Pest damage requires sorting.");
        }
        else if(CoffeeCuppingScore is null || category != (!CoffeeFermentDefect && CoffeeCuppingScore >= 80 ? "SPECIALTY_COFFEE" : "COMMERCIAL_COFFEE")) throw new ArgumentException("Invalid coffee category.");
        QualityScore=score; QualityCategory=category;
    }

    public bool IsReadyForCertification => Status == "GRADED" && QualityScore is not null && QualityCategory is not null;

    public void Certify()
    {
        Require(IsReadyForCertification, "The batch needs an assigned quality score.");
        Status = "CERTIFIED";
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
