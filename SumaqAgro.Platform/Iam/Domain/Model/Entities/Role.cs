using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.Entities;

/// <summary>
///     Represents an access role a <see cref="User" /> can hold.
/// </summary>
/// <remarks>
///     The catalog is seeded at startup from <see cref="ERoles" />, so the table always
///     carries exactly the three supported roles of the platform.
/// </remarks>
public class Role
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Role" /> entity.
    /// </summary>
    /// <param name="name">The role of the catalog.</param>
    public Role(ERoles name)
    {
        Name = name;
    }

    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    public Role() : this(ERoles.Farmer)
    {
    }

    /// <summary>
    ///     Gets the unique identifier of the role.
    /// </summary>
    public RoleId Id { get; }

    /// <summary>
    ///     Gets the role of the catalog.
    /// </summary>
    public ERoles Name { get; private set; }

    /// <summary>
    ///     Gets the users holding this role.
    /// </summary>
    public ICollection<User> Users { get; } = new List<User>();

    /// <summary>
    ///     Gets the name of the role as exchanged by the REST contract.
    /// </summary>
    /// <returns>The role name, for example <c>ROLE_FARMER</c>.</returns>
    public string ToRoleName() => Name.ToRoleName();
}
