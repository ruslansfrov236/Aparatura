namespace aparatura.business.Abstract.Handler;

public interface ITokenHandler
{
     Token CreateAccessToken(int days, AppUser appUser);
     string DecryptRefreshToken(string encryptedToken);
     string GenerateRefreshToken();
}