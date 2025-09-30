using Microsoft.AspNetCore.Mvc;

namespace AdminLTEApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("username") != null)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "Sahroni kiyute" && password == "123")
            {
                HttpContext.Session.SetString("username", username);
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Username atau Password salah!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
