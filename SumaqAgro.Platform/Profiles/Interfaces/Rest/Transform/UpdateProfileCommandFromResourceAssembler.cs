using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class UpdateProfileCommandFromResourceAssembler
{
    public static UpdateProfileCommand ToCommandFromResource(long id, UpdateProfileResource resource) => new(id, resource.FirstName, resource.LastName, resource.PhoneNumber, resource.PhotoUrl, resource.PreferredLanguage, resource.Dni);
}
