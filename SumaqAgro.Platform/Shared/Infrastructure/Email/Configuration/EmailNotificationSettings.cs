namespace SumaqAgro.Platform.Shared.Infrastructure.Email.Configuration;

/// <summary>
///     Settings of the shared notification email sender.
/// </summary>
/// <remarks>
///     Bound from the <c>Notifications:Email</c> section of the application configuration.
/// </remarks>
public class EmailNotificationSettings
{
    /// <summary>
    ///     Gets or sets a value indicating whether notification emails are delivered.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    ///     Gets or sets the Brevo credentials and sender identity.
    /// </summary>
    public BrevoSettings Brevo { get; set; } = new();
}

/// <summary>
///     Credentials and sender identity of the Brevo transactional email API.
/// </summary>
public class BrevoSettings
{
    /// <summary>
    ///     Gets or sets the Brevo API key with the transactional emails permission.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the verified sender address.
    /// </summary>
    public string SenderEmail { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the display name of the sender.
    /// </summary>
    public string SenderName { get; set; } = "SumaqAgro";
}
