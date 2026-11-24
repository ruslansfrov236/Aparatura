namespace aparatura.entity.Dto;

public sealed class JwtDto
{
    public string JwtAudience { get; set; }
    public string JwtIssuer { get; set; }
    public string JwtSecret { get; set; }
    public string EncryptionKey { get; set; }
}