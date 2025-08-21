using Ecommerce.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Ecommerce.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "CART_SESSION";

        // Get cart from session
        private List<Product> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CART_KEY);
            return string.IsNullOrEmpty(cartJson)
                ? new List<Product>()
                : JsonSerializer.Deserialize<List<Product>>(cartJson) ?? new List<Product>();
        }

        // Save cart to session
        private void SaveCart(List<Product> cart)
        {
            HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            ViewData["Message"] = "Your Shopping Cart Items.";
            ViewData["CartItems"] = cart;
            return View();
        }

        public IActionResult Add(int id, string name, string category, decimal price)
        {
            var cart = GetCart();
            cart.Add(new Product { Id = id, Name = name, Category = category, Price = price });
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            var username = HttpContext.Session.GetString("USER_SESSION");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "User");
            }

            var cart = GetCart();
            ViewData["Message"] = "Proceed to checkout!";
            ViewData["CartItems"] = cart;
            return View();
        }
    }
}
