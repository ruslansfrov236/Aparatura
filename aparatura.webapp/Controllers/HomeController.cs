using aparatura.business;
using aparatura.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace aparatura.webapp.Controllers
{
    public class HomeController(IHeaderManager headerManager,
        IFileHandler fileHandler,
        IWhyChooseManager whyChooseManager,
        IInfoManager infoManager,
        ICategoryManager categoryManager ,
        IDisplayValueManager displayValueManager,
        IServicesManager servicesManager, 
        IAboutManager aboutManager,
        IStaticticManager staticticManager,
        IHeaderButtonManager headerButtonManager,
        IFeatureManager featureManager,
        IMemoryCache _cache
        ) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var key = EntityName.HomePage;
            if (!_cache.TryGetValue(key, out HomeDto? vm))
            {
                var header = await headerManager.GetClientAll();
                var categories = await categoryManager.GetClientAll();
                var value = await displayValueManager.GetClientAll(DisplayValueType.Header);
                var aboutvalue = await displayValueManager.GetClientAll(DisplayValueType.About);
                var topValue = await displayValueManager.GetValueType(DisplayValueType.Top);
                var headerbutton = await headerButtonManager.GetClientAll();
                var why = await whyChooseManager.GetClientAll();
                var services = await servicesManager.GetClientAll();
                var info = await infoManager.GetClientAll(InfoType.Category);
                var about = await aboutManager.GetClientAll();
                var statistic = await staticticManager.GetClientAll();
                var feature = await featureManager.GetClientAll();
                vm = new HomeDto(
                    header,
                    categories,
                    info,
                    value,
                    why,
                    services,
                    about,
                    statistic,
                    topValue,
                    aboutvalue,
                    headerbutton,
                    feature
                );

                _cache.Set(
                    key,
                    vm,
                    TimeSpan.FromMinutes(5)
                );
            }

           await fileHandler.SetCacheForExistingImagesAsync();
            ViewBag.ImageUrl = Configuration.AzureImageUrl;
            return View(vm);
        }
    }
}
