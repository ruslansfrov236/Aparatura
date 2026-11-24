using Microsoft.Extensions.Configuration;
using aparatura.entity.Dto.Generic;
using Microsoft.Extensions.Hosting;

namespace aparatura.data
{
    public static class Configuration
    {
        public static IConfigurationManager ConfigurationManager
        {
            get
            {
                var configurationManager = new ConfigurationManager();

                var environment =
                    Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

                if (environment == Environments.Development)
                {
                    configurationManager.SetBasePath(
                        Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "../aparatura.webapp"
                        )
                    );
                }
                else
                {
                    configurationManager.SetBasePath(
                        Directory.GetCurrentDirectory()
                    );
                }

                configurationManager.AddJsonFile(
                    environment == Environments.Development
                        ? "appsettings.Production.json" :"appsettings.Production.json",
                    optional: false,
                    reloadOnChange: true
                );

                return configurationManager
                       ?? throw  new InternalServerException(ErrorMessages.SystemConfigurationInvalid(EntityName.Configuration));
            }
        }

          
        

        public static IConfigurationSection JwtSection =>
            ConfigurationManager.GetSection("JWT");

        public static IConfigurationSection? AzureSectiom =>ConfigurationManager.GetSection("AzureStorage") 
                                                            ??  throw new InternalServerException(ErrorMessages.SystemConfigurationInvalid((EntityName.AzureStorage)));
       
        public static AzureDto AzureStorage => AzureSectiom?.Get<AzureDto>()   
                                               ??  throw new InternalServerException(ErrorMessages.SystemConfigurationInvalid((EntityName.AzureStorage)));
        public static string AzureImageUrl => ConfigurationManager["AzureImageUrl"]   ??  throw new InternalServerException(ErrorMessages.SystemConfigurationInvalid((EntityName.AzureStorage)));
        
        public static JwtDto Jwt =>
            JwtSection.Get<JwtDto>()
            ?? throw new InternalServerException(
                ErrorMessages.SystemConfigurationInvalid(EntityName.JWT));
        public static string SqlConnectionString => ConfigurationManager.GetConnectionString("SqlConnectionString") ?? throw new InternalServerException(ErrorMessages.SystemConfigurationInvalid((EntityName.Sql)));
       
       
    }
    
}
