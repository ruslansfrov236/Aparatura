

using aparatura.data.Abstract;

namespace aparatura.webapp.Filter
{
    public sealed class GlobalExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly RequestDelegate _next;
        private readonly ITempDataDictionaryFactory _tempDataFactory;
      

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, RequestDelegate next,
            ITempDataDictionaryFactory tempDataFactory )
        {
            _logger = logger;
            _next = next;
            _tempDataFactory = tempDataFactory;
           
        }
        


        public async Task InvokeAsync(HttpContext context)
        {


            
            try
            {
                await _next(context);
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                var tempData = _tempDataFactory.GetTempData(context);

                tempData.Set("Alert",
                    new AlertMessageDto("Xəta", ex.Message, MessageType.Error));

                tempData.Save();

                var referer = context.Request.Headers.Referer.ToString();

                var returnUrl = string.IsNullOrWhiteSpace(referer)
                    ? "/"
                    : referer;

                switch (ex)
                {
                    case UnauthorizedException:
                        context.Response.Redirect("/Access/Login");
                        break;

                    case NotFoundException:
                    case BadRequestException:
                    default:
                        context.Response.Redirect(returnUrl);
                        break;
                }

                return;
            }
        }


private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = exception switch
            {

                               NotFoundException => new ErrorMessage(404, "Resource not found ", exception.Message),
                               BadRequestException => new ErrorMessage(400, "Validation error", exception.Message),
                               UnauthorizedException => new ErrorMessage(401, "Unauthorized access ", exception.Message),
                               
                               _ => new ErrorMessage(500, "Internal server error", exception.Message)
 
            };

            
            context.Response.StatusCode = response.statusCode;
            return Task.CompletedTask;
            }
        }
}
