
namespace aparatura.webapp.Filter;

public sealed class RedirectAuthenticatedUserFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (!HttpMethods.IsGet(context.HttpContext.Request.Method))
        {
            await next();
            return; 
        }
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated == true)
        {
            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();

            if (controller == "Access" && action == "Login")
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" });

                return;
            }
        }

        await next();
    }
}