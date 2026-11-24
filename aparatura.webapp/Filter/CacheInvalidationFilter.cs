using aparatura.data.Context;
using aparatura.entity.Entity.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

public class CacheInvalidationFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public CacheInvalidationFilter(
        ApplicationDbContext context,
        IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
      
        var controllerName = context.Controller
            .GetType()
            .Name
            .Replace("Controller", "");

      
        var executedContext = await next();

       
        if (!HttpMethods.IsPost(context.HttpContext.Request.Method)) return;
        if (executedContext.Exception != null)
            return;

      
       


        switch (controllerName)
        {
           case "About": 
               _cache.Remove(CacheKey.AboutAdminCacheKey); 
               _cache.Remove(CacheKey.AboutUICacheKey); 
               _cache.Remove(EntityName.HomePage);
               break;
              case "Brand":
                  _cache.Remove(CacheKey.BrandAdminCacheKey); 
                  _cache.Remove(CacheKey.BrandUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Category":
                  _cache.Remove(CacheKey.CategoryAdminCacheKey); 
                  _cache.Remove(CacheKey.CategoryUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "DisplayValue":
                  _cache.Remove(CacheKey.DisplayValueAdminCacheKey); 
                  _cache.Remove(CacheKey.DisplayValueUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
               
                  break;
              case "Feature" :
                  _cache.Remove(CacheKey.FeatureAdminCacheKey); 
                  _cache.Remove(CacheKey.FeatureUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "HeaderAnimasiya":
                  _cache.Remove(CacheKey.HeaderAnimasiyaAdminCacheKey); 
                  _cache.Remove(CacheKey.HeaderAnimasiyaUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "HeaderButton":
                  _cache.Remove(CacheKey.HeaderButtonAdminCacheKey); 
                  _cache.Remove(CacheKey.HeaderButtonUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Header":
                  _cache.Remove(CacheKey.HeaderAdminCacheKey); 
                  _cache.Remove(CacheKey.HeaderUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Info" :
                  _cache.Remove(CacheKey.InfoAdminCacheKey); 
                  _cache.Remove(CacheKey.InfoUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "LegalDocument":
                  _cache.Remove(CacheKey.LegalDocumentAdminCacheKey); 
                  _cache.Remove(CacheKey.LegalDocumentUICacheKey); 
                  break;
              case "Product":
                  _cache.Remove(CacheKey.ProductAdminCacheKey); 
                  _cache.Remove(CacheKey.ProductUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Services":
                  _cache.Remove(CacheKey.ServicesAdminCacheKey); 
                  _cache.Remove(CacheKey.ServicesUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Social":
                  _cache.Remove(CacheKey.SocialAdminCacheKey); 
                  _cache.Remove(CacheKey.SocialUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "Statistic":
                  _cache.Remove(CacheKey.StatisticAdminCacheKey); 
                  _cache.Remove(CacheKey.StatisticUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "SubCategory":
                  _cache.Remove(CacheKey.SubCategoryAdminCacheKey); 
                  _cache.Remove(CacheKey.SubCategoryUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              case "WhyChoose":
                  _cache.Remove(CacheKey.WhyChooseAdminCacheKey); 
                  _cache.Remove(CacheKey.WhyChooseUICacheKey); 
                  _cache.Remove(EntityName.HomePage);
                  break;
              
        }
       
    }
}