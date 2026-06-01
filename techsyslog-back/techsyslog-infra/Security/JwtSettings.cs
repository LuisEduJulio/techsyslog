namespace Techsyslog.Infra.Security;
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = "TechsysLog-Super-Secret-Key-Min-32-Chars!";
    public string Issuer { get; set; } = "techsyslog-api";
    public string Audience { get; set; } = "techsyslog-front";
    public int ExpirationHours { get; set; } = 8;
}