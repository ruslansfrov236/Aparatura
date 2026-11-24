





namespace aparatura.data
{
    public static class ServiceRegistration
    {
        public static void AddJWTResponse(this IServiceCollection services )
        {

            var jwt = Configuration.Jwt;
            
            var key = Encoding.UTF8.GetBytes(jwt.JwtSecret);

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = true,
                        ValidateIssuer = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true, // Token müddəti yoxlanacaq
                        ClockSkew = TimeSpan.Zero, // Token vaxt fərqini sıfıra endirir
                        ValidAudience = jwt.JwtAudience,
                        ValidIssuer = jwt.JwtIssuer,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };
                });
        }
        public static void AddDataRegistration(this IServiceCollection services)
        {

            services.Configure<JwtDto>(Configuration.JwtSection);
           services.Configure<AzureDto>(Configuration.AzureSectiom);
     
            services.AddHttpContextAccessor();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(Configuration.SqlConnectionString , sql =>
                {
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                });
            });
            services.AddTransient<IUnitOfWork, UnitOfWork>();
           
            services.AddIdentity<AppUser, AppRole>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;

                    options.User.RequireUniqueEmail = true;
                    options.User.AllowedUserNameCharacters =
                        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                    options.SignIn.RequireConfirmedEmail = true;
                    options.SignIn.RequireConfirmedAccount = true;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                }).AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();
             }
        
    }
}
    
    

