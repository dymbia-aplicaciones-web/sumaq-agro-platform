namespace SumaqAgro.Platform.Profiles.Domain.Model;

/// <summary>
///     Enumerates the errors the Profiles bounded context can report to the REST layer.
/// </summary>
public enum ProfilesError
{
    None,
    DuplicateProfile,
    InvalidData,
    CooperativeProRequired,
    MemberQuotaExceeded,
    MemberAccountNotFound,
    MemberAlreadyLinked,
    InvalidAgronomist,
    AgronomistNotInTeam,
    PlotOwnerNotMember,
    FieldPlotNotFound,
    AdvisorPlanRequired,
    ProfileNotFound,
    CooperativeNotFound,
    AgronomistAssignmentNotFound,
    CooperativeMemberNotFound,
    AgronomistInvitationNotFound,
    DuplicateDni,
    DuplicateRuc,
    MemberAlreadyInCooperative,
    PlotAlreadyAssigned,
    AdvisorPlotQuotaExceeded,
    NotCooperativeDirector,
    InvalidRequestParameters,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
