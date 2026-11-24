using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace aparatura.webapp.Filter;

public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (!HttpMethods.IsPost(context.HttpContext.Request.Method))
        {
            await next();
            return;
        }

        if (context.ModelState.IsValid)
        {
            await next();
            return;
        }

        if (context.Controller is not Controller controller)
        {
            await next();
            return;
        }

        var model = context.ActionArguments.Values.FirstOrDefault();
        controller.ViewData.Model = model;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        switch (controllerName)
        {
            case "Role":
                controller.ViewBag.RoleModel = Enum.GetValues<RoleModel>()
                    .Select(x => new SelectListItem
                    {
                        Text = x.ToString(),
                        Value = ((int)x).ToString()
                    })
                    .ToList();
                break;

            case "HeaderButton":
                
                var _headerManager = context.HttpContext.RequestServices
                    .GetRequiredService<IHeaderManager>();
                var _headers = await _headerManager.GetAllAsync();
                controller.ViewBag.Header = _headers.Select(a => new SelectListItem()
                {
                    Text = a.Title,
                    Value = a.Id.ToString()
                }).ToList();
                break;
            case "Feature":
                var headerManager = context.HttpContext.RequestServices
                    .GetRequiredService<IHeaderManager>();
                var headers = await headerManager.GetAllAsync();
              controller.ViewBag.Header = headers.Select(a => new SelectListItem()
                {
                    Text = a.Title,
                    Value = a.Id.ToString()
                }).ToList();
                break;
            case "DisplayValue":
              controller.ViewBag.DisplayValueType  = Enum.GetValues<DisplayValueType>()
                    .Select(x => new SelectListItem
                    {
                        Text = x.ToString(),
                        Value = ((int)x).ToString()
                    })
                    .ToList();
                break;
            case "Product":
            {
                var categoryManager = context.HttpContext.RequestServices
                    .GetRequiredService<ICategoryManager>();

                var brandManager = context.HttpContext.RequestServices
                    .GetRequiredService<IBrandManager>();

                var subCategoryManager = context.HttpContext.RequestServices
                    .GetRequiredService<ISubCategoryManager>();

                controller.ViewBag.Categories = await categoryManager.GetClientAll();
                controller.ViewBag.Brands = await brandManager.GetClientAll();
                controller.ViewBag.SubCategories = await subCategoryManager.GetClientAll();

                break;
            }

            case "Info":
                controller.ViewBag.InfoType = Enum.GetValues<InfoType>()
                    .Select(x => new SelectListItem
                    {
                        Text = x.ToString(),
                        Value = ((int)x).ToString()
                    })
                    .ToList();
                break;

           

            case "LegalDocument":
                controller.ViewBag.LegalDocument = Enum.GetValues<LegalDocumentType>()
                    .Select(x => new SelectListItem
                    {
                        Text = x.ToString(),
                        Value = ((int)x).ToString()
                    })
                    .ToList();
                break;
            
           
            case "Statistic":
                var aboutManager = context.HttpContext.RequestServices
                    .GetRequiredService<IAboutManager>();
                var about = await aboutManager.GetClientList();
                controller.ViewBag.About = about.Select(a=> new SelectListItem()
                {
                    Text = a.Title,
                    Value = a.Id.ToString()
                }).ToList();
               
                break;
            
            case "SubCategory":
                var categoryManagers = context.HttpContext.RequestServices
                    .GetRequiredService<ICategoryManager>();
                var category = await categoryManagers.GetClientAll();
                controller.ViewBag.Category = category;
                break;
        }
        

        context.Result = controller.View(actionName, model);
    }
}