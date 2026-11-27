using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Reassign agronomist resource for the REST API.
/// </summary>
/// <param name="AgronomistUserId">The IAM account of the new agronomist.</param>
public record ReassignAgronomistResource(
    [param: Required, Range(1, long.MaxValue, ErrorMessage = "Range")] long AgronomistUserId);
