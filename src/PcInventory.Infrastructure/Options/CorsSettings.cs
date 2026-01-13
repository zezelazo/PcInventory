namespace PcInventory.Infrastructure.Options;

public sealed class CorsSettings
{
    public const string SectionName = "Cors";

    public string[] AllowedOrigins { get; set; } = [];
    public string[] AllowedMethods { get; set; } = ["GET", "POST", "PUT", "DELETE"];
    public string[] AllowedHeaders { get; set; } = ["Content-Type", "Authorization"];
    public bool AllowCredentials { get; set; } = false;
}
