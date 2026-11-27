namespace SumaqAgro.Platform.Shared.Interfaces.Rest.Resources;

/// <summary>
///     Generic message resource for REST responses that only carry a confirmation text.
/// </summary>
/// <param name="Message">The localized message.</param>
public record MessageResource(string Message);
