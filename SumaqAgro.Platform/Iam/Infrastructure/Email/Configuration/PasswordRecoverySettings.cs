namespace SumaqAgro.Platform.Iam.Infrastructure.Email.Configuration;

public class PasswordRecoverySettings
{
    public bool Enabled { get; set; }
    public string ResetUrl { get; set; } = string.Empty;
    public BrevoPasswordRecoverySettings Brevo { get; set; } = new();
}
