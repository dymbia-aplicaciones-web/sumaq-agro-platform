using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Link cooperative member account resource for the REST API.
/// </summary>
/// <param name="UserId">The IAM account to link to the member.</param>
public record LinkCooperativeMemberAccountResource(
    [property: Required, Range(1, long.MaxValue)] long UserId);
