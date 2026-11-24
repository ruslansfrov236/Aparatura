namespace aparatura.business
{
    public static class ServiceRegistration
    {
        public static void AddBusinessServices(this IServiceCollection services)
        {


            services.AddHttpContextAccessor();
            services.AddTransient<IFileHandler, FileHandler>();
            services.AddTransient<ITokenHandler, E::TokenHandler>();
            services.AddScoped<IAuthManager, AuthManager>();
            services.AddScoped<IUserManager,UserManager>();
            services.AddScoped<IAboutManager, AboutManager>();  
            services.AddScoped<IBrandManager, BrandManager>();
            services.AddScoped<ICategoryManager, CategoryManager>();
            services.AddScoped<IContactManager, ContactManager>();
            services.AddScoped<IDisplayValueManager, DisplayValueManager>();
            services.AddScoped<IFeatureManager, FeatureManager>();
            services.AddScoped<IHeaderButtonManager, HeaderButtonManager>();
            services.AddScoped<IHeaderAnimasiyaManager, HeaderAnimasiyaManager>();
            services.AddScoped<IHeaderManager, HeaderManager>();
            services.AddScoped<IInfoManager, InfoManager>();
            services.AddScoped<ILegalDocumentManager, LegalDocumentManager>();
            services.AddScoped<IMessageManager, MessageManager>();
            services.AddScoped<IMessageValueManager, MessageValueManager>();
            services.AddScoped<IMessageViewManager, MessageViewManager>();
            services.AddScoped<IProductManager, ProductManager>();
            services.AddScoped<IProductViewManager, ProductViewManager>();
            services.AddScoped<IRoleManager, RoleManager>();
            services.AddScoped<ISocialManager, SocialManager>();
            services.AddScoped<IStaticticManager, StaticticManager>();
            services.AddScoped<IServicesManager, ServicesManager>();
            services.AddScoped<ISubCategoryManager, SubCategoryManager>();
            services.AddScoped<IWhyChooseManager, WhyChooseManager>();
            services.AddScoped<IWhyValueManager, WhyValueManager>();


        }
    }
}
