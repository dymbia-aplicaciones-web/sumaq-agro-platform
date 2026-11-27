using SumaqAgro.Platform.Shared.Domain.Model.Errors;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Errors;

/// <summary>
///     Catalog of domain errors of the Profiles bounded context.
/// </summary>
public static class ProfilesErrors
{
    public static readonly Error DuplicateProfile = Error.Conflict("Profiles.DuplicateProfile", "A profile for this user already exists.");
    public static readonly Error InvalidData = Error.Validation("Profiles.InvalidData", "The profile data is invalid.");
    public static readonly Error CooperativeProRequired = Error.Validation("Profiles.CooperativeProRequired", "A current Cooperative Pro subscription is required.");
    public static readonly Error MemberQuotaExceeded = Error.Validation("Profiles.MemberQuotaExceeded", "The cooperative reached its member quota.");
    public static readonly Error MemberAccountNotFound = Error.Validation("Profiles.MemberAccountNotFound", "No producer account uses this email.");
    public static readonly Error MemberAlreadyLinked = Error.Conflict("Profiles.MemberAlreadyLinked", "The member is already linked to an account.");
    public static readonly Error InvalidAgronomist = Error.Validation("Profiles.InvalidAgronomist", "The user is not registered as an agronomist.");
    public static readonly Error AgronomistNotInTeam = Error.Validation("Profiles.AgronomistNotInTeam", "The agronomist is not part of the technical team.");
    public static readonly Error PlotOwnerNotMember = Error.Validation("Profiles.PlotOwnerNotMember", "The plot owner is not an active member of the cooperative.");
    public static readonly Error FieldPlotNotFound = Error.NotFound("Profiles.FieldPlotNotFound", "The field plot was not found.");
    public static readonly Error AdvisorPlanRequired = Error.Validation("Profiles.AdvisorPlanRequired", "A current Technical Advisor subscription is required.");
    public static readonly Error ProfileNotFound =
        Error.NotFound("Profiles.ProfileNotFound", "The specified profile was not found.");

    public static readonly Error CooperativeNotFound =
        Error.NotFound("Profiles.CooperativeNotFound", "The specified cooperative was not found.");

    public static readonly Error AgronomistAssignmentNotFound =
        Error.NotFound("Profiles.AgronomistAssignmentNotFound", "The specified assignment was not found.");

    public static readonly Error CooperativeMemberNotFound =
        Error.NotFound("Profiles.CooperativeMemberNotFound", "The specified member was not found.");

    public static readonly Error AgronomistInvitationNotFound =
        Error.NotFound("Profiles.AgronomistInvitationNotFound", "The specified invitation was not found.");

    public static readonly Error DuplicateRuc =
        Error.Conflict("Profiles.DuplicateRuc", "The specified RUC is already registered.");

    public static readonly Error DuplicateDni =
        Error.Conflict("Profiles.DuplicateDni", "The specified DNI is already registered in the cooperative.");

    public static readonly Error MemberAlreadyInCooperative =
        Error.Conflict("Profiles.MemberAlreadyInCooperative", "The member already belongs to the cooperative.");

    public static readonly Error PlotAlreadyAssigned =
        Error.Conflict("Profiles.PlotAlreadyAssigned", "The plot already has an active assignment.");

    public static readonly Error AdvisorPlotQuotaExceeded =
        Error.Conflict("Profiles.AdvisorPlotQuotaExceeded",
            "The agronomist has reached the active plot assignment limit.");


    public static readonly Error NotCooperativeDirector =
        Error.Forbidden("Profiles.NotCooperativeDirector",
            "Only a cooperative director can perform this operation.");

    public static readonly Error InvalidRequestParameters =
        Error.Validation("Profiles.InvalidRequestParameters", "The request parameters are not valid.");

    public static readonly Error AssignmentInactive =
        Error.Conflict("Profiles.AgronomistAssignmentNotFound", "The assignment is inactive.");

    public static readonly Error AssignmentChanged =
        Error.Conflict("Profiles.PlotAlreadyAssigned", "The assignment changed. Retry the request.");
}
