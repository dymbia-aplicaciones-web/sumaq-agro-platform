namespace SumaqAgro.Platform.Shared.Infrastructure.Monitoring.AgroMonitoring;

internal static class AgroMonitoringConfiguration
{
    public static string? GetApiKey(this IConfiguration configuration)
    {
        var key = configuration["AgroMonitoring:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
            key = configuration["AGROMONITORING_API_KEY"];

        return string.IsNullOrWhiteSpace(key) ? null : key;
    }
}
