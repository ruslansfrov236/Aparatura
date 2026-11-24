using aparatura.business;
using aparatura.business.Validator.AbstractValidator;
using aparatura.data;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddMemoryCache();
builder.Services.AddHealthChecks();
builder.Services
    .AddControllersWithViews(options =>
    {
        options.Filters.Add<ValidationFilter>();
        options.Filters.Add<RedirectAuthenticatedUserFilter>();
        options.Filters.Add<CacheInvalidationFilter>();

        options.ModelValidatorProviders.Clear();
    })
    .AddCookieTempDataProvider();

builder.Services.AddValidatorsFromAssemblyContaining();
builder.Services.AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();

builder.Services.AddJWTResponse();
builder.Services.AddCompressionProvider();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddRazorPages();

builder.Services.AddDataRegistration();
builder.Services.AddBusinessServices();
var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandler>();



app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.MapStaticAssets();

app.UseRouting();


// --------------------------------------------------
// Session / Authentication
// --------------------------------------------------
app.UseSecurityHeaders();
app.UseSession();

app.UseAuthorization();


// --------------------------------------------------
// Custom Middleware
// --------------------------------------------------

app.UseMiddleware<CompressResponseMiddleware>();


// --------------------------------------------------
// Razor Pages
// --------------------------------------------------

app.MapRazorPages()
   .WithStaticAssets();


// --------------------------------------------------
// Admin Routes
// --------------------------------------------------


app.MapHealthChecks("/health");
app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");


// --------------------------------------------------
// Default MVC Route
// --------------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();