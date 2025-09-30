using Microsoft.AspNetCore.Mvc;

namespace AdminLTEApp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("username") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}
