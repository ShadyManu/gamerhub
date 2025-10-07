using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Identity.Models;

[Table("REALM")]
public class RealmModel
{
    public required string Id { get; init; }

    [Column("access_code_lifespan")]
    public int? AccessCodeLifespan { get; init; }

    [Column("user_action_lifespan")]
    public int? UserActionLifespan { get; init; }

    [Column("access_token_lifespan")]
    public int? AccessTokenLifespan { get; init; }

    [Column("account_theme")]
    public string? AccountTheme { get; init; }

    [Column("admin_theme")]
    public string? AdminTheme { get; init; }

    [Column("email_theme")]
    public string? EmailTheme { get; init; }

    public required bool Enabled { get; init; }

    [Column("events_enabled")]
    public required bool EventsEnabled { get; init; }

    [Column("events_expiration")]
    public long? EventsExpiration { get; init; }

    [Column("login_theme")]
    public string? LoginTheme { get; init; }

    public string? Name { get; init; }

    [Column("not_before")]
    public required int NotBefore { get; init; }

    [Column("password_policy")]
    public string? PasswordPolicy { get; init; }

    [Column("registration_allowed")]
    public required bool RegistrationAllowed { get; init; }

    [Column("remember_me")]
    public required bool RememberMe { get; init; }

    [Column("reset_password_allowed")]
    public required bool ResetPasswordAllowed { get; init; }

    public required bool Social { get; init; }

    [Column("ssl_required")]
    public string? SslRequired { get; init; }

    [Column("sso_idle_timeout")]
    public int? SsoIdleTimeout { get; init; }

    [Column("sso_max_lifespan")]
    public int? SsoMaxLifespan { get; init; }

    [Column("update_profile_on_soc_login")]
    public required bool UpdateProfileOnSocLogin { get; init; }

    [Column("verify_email")]
    public required bool VerifyEmail { get; init; }

    [Column("master_admin_client")]
    public Guid? MasterAdminClient { get; init; }

    [Column("login_lifespan")]
    public int? LoginLifespan { get; init; }

    [Column("internationalization_enabled")]
    public required bool InternationalizationEnabled { get; init; }

    [Column("default_locale")]
    public string? DefaultLocale { get; init; }

    [Column("reg_email_as_username")]
    public required bool RegEmailAsUsername { get; init; }

    [Column("admin_events_enabled")]
    public required bool AdminEventsEnabled { get; init; }

    [Column("admin_events_details_enabled")]
    public required bool AdminEventsDetailsEnabled { get; init; }

    [Column("edit_username_allowed")]
    public required bool EditUsernameAllowed { get; init; }

    [Column("otp_policy_counter")]
    public int? OtpPolicyCounter { get; init; }

    [Column("otp_policy_window")]
    public int? OtpPolicyWindow { get; init; }

    [Column("otp_policy_period")]
    public int? OtpPolicyPeriod { get; init; }

    [Column("otp_policy_digits")]
    public int? OtpPolicyDigits { get; init; }

    [Column("otp_policy_alg")]
    public string? OtpPolicyAlg { get; init; }

    [Column("otp_policy_type")]
    public string? OtpPolicyType { get; init; }

    [Column("browser_flow")]
    public string? BrowserFlow { get; init; }

    [Column("registration_flow")]
    public string? RegistrationFlow { get; init; }

    [Column("direct_grant_flow")]
    public string? DirectGrantFlow { get; init; }

    [Column("reset_credentials_flow")]
    public string? ResetCredentialsFlow { get; init; }

    [Column("client_auth_flow")]
    public string? ClientAuthFlow { get; init; }

    [Column("offline_session_idle_timeout")]
    public int? OfflineSessionIdleTimeout { get; init; }

    [Column("revoke_refresh_token")]
    public required bool RevokeRefreshToken { get; init; }

    [Column("access_token_life_implicit")]
    public int? AccessTokenLifeImplicit { get; init; }

    [Column("login_with_email_allowed")]
    public required bool LoginWithEmailAllowed { get; init; }

    [Column("duplicate_emails_allowed")]
    public required bool DuplicateEmailsAllowed { get; init; }

    [Column("docker_auth_flow")]
    public string? DockerAuthFlow { get; init; }

    [Column("refresh_token_max_reuse")]
    public int? RefreshTokenMaxReuse { get; init; }

    [Column("allow_user_managed_access")]
    public required bool AllowUserManagedAccess { get; init; }

    [Column("sso_max_lifespan_remember_me")]
    public int? SsoMaxLifespanRememberMe { get; init; }

    [Column("sso_idle_timeout_remember_me")]
    public int? SsoIdleTimeoutRememberMe { get; init; }

    [Column("default_role")]
    public string? DefaultRole { get; init; }
}
