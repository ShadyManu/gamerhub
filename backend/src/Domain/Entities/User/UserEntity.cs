using Domain.Entities.Common;
using Domain.Enums;

namespace Domain.Entities.User;

public class UserEntity : AuditableEntity
{
    public required string Username { get; set; }
    public required string Email { get; init; }
    public required bool EmailVerified { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required LanguageEnum AppLanguage { get; set; }
    public virtual List<UserFileResourceEntity> FileResources { get; init; } = [];
}