namespace aparatura.business.Concrete.Manager;

public sealed class AuthManager(UserManager<AppUser> userManager , SignInManager<AppUser> _signInManager, ITokenHandler tokenHandler , IHttpContextAccessor contextAccessor):IAuthManager
{
    public async Task<Token> LoginAsync(LoginDto loginDto)
    {
        AppUser user = await userManager.FindByEmailAsync(loginDto.Email) ?? throw new UnauthorizedException(ErrorMessages.NotFound(EntityName.User));
        
        
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException(ErrorMessages.InvalidEmailOrPassword);

 
        var accessToken = tokenHandler.CreateAccessToken( 90, user); 
        var refreshToken = tokenHandler.GenerateRefreshToken();

        var _token = new TokenDto

        {
            AccessToken = accessToken.GetToken.AccessToken,
            RefreshToken = refreshToken,
            ExpiredAt = DateTime.UtcNow.AddMinutes(loginDto.accessTokenLifeTimeInMinutes)
        };
        var token = new Token()
        {
            GetToken = _token,
            User = user
        };
        return token;
    }

    public async Task LogOut()
    {
        var httpContext = contextAccessor.HttpContext
                          ?? throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);

        if (!httpContext.Request.Cookies.TryGetValue("accessToken", out var accessToken))
            throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);

        var token = new JwtSecurityTokenHandler();

        if (!token.CanReadToken(accessToken))
            throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);

        var jwtToken = token.ReadJwtToken(accessToken);

        var username = jwtToken.Claims
            .FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;

        if (string.IsNullOrWhiteSpace(username))
            throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);

        var user = await userManager.FindByNameAsync(username);

        if (user is null)
            throw new UnauthorizedException(ErrorMessages.UserNotFound(username));

        httpContext.Response.Cookies.Delete("accessToken");
        httpContext.Response.Cookies.Delete("refreshToken");
    }
}