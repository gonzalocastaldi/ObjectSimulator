namespace Domain.Enums;

/// <summary>
/// Specifies the type of access control.
/// </summary>
public enum AccessType
{
    /// <summary>
    /// Represents public access, allowing unrestricted access.
    /// </summary>
    Public,

    /// <summary>
    /// Represents private access, restricting access to the containing type.
    /// </summary>
    Private,

    /// <summary>
    /// Represents protected access, allowing access within the containing type and derived types.
    /// </summary>
    Protected
}
