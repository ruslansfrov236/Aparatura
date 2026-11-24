namespace aparatura.entity.Dto;

public sealed class TokenDto
{
   public  string RefreshToken { get; set; }
  public string AccessToken { get; set; }
  public DateTime ExpiredAt { get; set; }
};
