using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record PublishRegionalBulletinResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long AgronomistId,
    [param: Required(ErrorMessage="Required")] string Region,
    [param: Required(ErrorMessage="Required")] string Title,
    string? Content = null);
