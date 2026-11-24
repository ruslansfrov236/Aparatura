



namespace aparatura.webapp.Controllers
{
    public class AccessController(IAuthManager authManager) : Controller
    {
      
        public IActionResult Login()
        => View();
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model)
        {
            await authManager.LoginAsync(model);
            return Redirect("/admin");
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await authManager.LogOut();
            return RedirectToAction("/");
        }
    }
}
