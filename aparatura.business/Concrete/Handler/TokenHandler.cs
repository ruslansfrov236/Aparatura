namespace aparatura.business.Concrete.Handlers
{
    public sealed class TokenHandler : ITokenHandler
    {
        private readonly JwtDto _jwt;

        public TokenHandler(IOptions<JwtDto> options)
        {
            _jwt = options.Value;
        }

        public Token CreateAccessToken(int days, AppUser appUser)
        {
            var token = new Token();

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.JwtSecret));

            SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            token.GetToken.ExpiredAt = DateTime.UtcNow.ToLocalTime().AddDays(days);

            var securityToken = new JwtSecurityToken(
                audience: _jwt.JwtAudience,
                issuer: _jwt.JwtIssuer,
                expires: token.GetToken.ExpiredAt,
                notBefore: DateTime.UtcNow,
                signingCredentials: credentials,
                claims: new List<Claim> { new Claim(ClaimTypes.Name, appUser.UserName) }

            );

            JwtSecurityTokenHandler tokenHandler = new();
            token.GetToken.AccessToken = tokenHandler.WriteToken(securityToken);

            return token;

        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }

        public string DecryptRefreshToken(string encryptedToken)
        {
            var key = _jwt.EncryptionKey;
            var keyBytes = Encoding.UTF8.GetBytes(key);

            if (keyBytes.Length != 32)
                throw new Exception("Key 32 simvol olmalıdır");

            var bytes = Convert.FromBase64String(encryptedToken);

            return Encoding.UTF8.GetString(bytes);
        }
    }
}