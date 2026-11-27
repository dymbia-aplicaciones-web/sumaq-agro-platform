using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public sealed record AssignAgronomistResource(
    [param: Range(1, long.MaxValue)] long CooperativeId,
    [param: Range(1, long.MaxValue)] long AgronomistUserId,
    [param: Range(1, long.MaxValue)] long PlotId);
