using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    public class UserController : Controller
    {
        private const string USER_KEY = "USER_SESSION";

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewData["Title"] = "Login";
            ViewData["Message"] = "Please login to continue.";
            ViewData["ReturnUrl"] = returnUrl ?? Url.Content("~/");
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password, string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(username) && password == "123")
            {
                HttpContext.Session.SetString(USER_KEY, username);
                return Redirect(!string.IsNullOrEmpty(returnUrl) ? returnUrl : "/Products");
            }

            ViewData["Title"] = "Login";
            ViewData["Message"] = "Invalid credentials. Use any username with password '123' (demo).";
            ViewData["ReturnUrl"] = returnUrl ?? Url.Content("~/");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove(USER_KEY);
            return RedirectToAction("Index", "Products");
        }
    }
}




