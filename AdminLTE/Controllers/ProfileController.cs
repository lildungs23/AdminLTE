// controller
using Microsoft.AspNetCore.Mvc;

namespace AdminLTEApp.Controllers
{
    // Kelas Pengontrol untuk menangani permintaan terkait Profil
    public class ProfileController : Controller
    {
        // Aksi Index (halaman utama)
        public IActionResult Index()
        {
            // Cek apakah variabel sesi "username" ada (pengguna sudah login)
            if (HttpContext.Session.GetString("username") == null)
                // Jika belum login, alihkan ke halaman Login pada Pengontrol Akun
                return RedirectToAction("Login", "Account");

            // Jika sudah login, tampilkan View (halaman) Profile
            return View();
        }
    }
}