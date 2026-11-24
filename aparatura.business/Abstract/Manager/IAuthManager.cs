namespace aparatura.business.Abstract.Handler;

public interface IAuthManager
{
    Task<Token> LoginAsync(LoginDto loginDto);
    Task LogOut();
}