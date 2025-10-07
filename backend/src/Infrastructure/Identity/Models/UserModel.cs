using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Identity.Models;

[Table("USER_ENTITY")]
public class UserModel
{
    public required string Id { get; init; }

    public string? Email { get; init; }

    [Column("email_constraint")]
    public string? EmailConstraint { get; init; }

    [Column("email_verified")]
    public required bool EmailVerified { get; init; }

    public required bool Enabled { get; init; }

    [Column("federation_link")]
    public string? FederationLink { get; init; }

    [Column("first_name")]
    public string? FirstName { get; init; }

    [Column("last_name")]
    public string? LastName { get; init; }

    [Column("realm_id")]
    public required string? RealmId { get; init; }

    public string? Username { get; init; }

    [Column("created_timestamp")]
    public long? CreatedTimestamp { get; init; }

    [Column("service_account_client_link")]
    public string? ServiceAccountClientLink { get; init; }

    [Column("not_before")]
    public required int NotBefore { get; init; }
}
