

namespace aparatura.entity.Dto.User;

public sealed record UpdateRefreshTokenDto(string refreshToken, AppUser user, int addOnAccessTokenDate);
