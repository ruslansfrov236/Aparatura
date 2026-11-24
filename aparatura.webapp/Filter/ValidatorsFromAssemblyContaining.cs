


namespace aparatura.webapp.Filter;

public static class ValidatorsFromAssemblyContaining
{

    public static void AddValidatorsFromAssemblyContaining(this IServiceCollection services)
    {

        #region Authorize
        services.AddValidatorsFromAssemblyContaining<LoginValidator>();

        #endregion

      
        #region Create Validator


        services.AddValidatorsFromAssemblyContaining<CreateAboutValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateBrandValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateDisplayValueValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateFeatureValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateHeaderButtonValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateHeaderAnimasiyaValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateHeaderValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateInfoValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateLegalDocumentValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateRoleValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateSocialValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateServicesValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateStatisticaValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateSubCategoryValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateWhyChooseDto>();
        
        #endregion

        #region Update Validator
        services.AddValidatorsFromAssemblyContaining<UpdateAboutValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateBrandValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateCategoryValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateDisplayValueValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateFeatureValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateHeaderButtonValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateHeaderAnimasiyaValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateHeaderValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateInfoValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateLegalDocumentValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateProductValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateRoleValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateSocialValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateServicesValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateStatisticaValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateSubCategoryValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateWhyChooseValidator>();

        

        #endregion
    }
    
}