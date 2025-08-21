

using Microsoft.AspNetCore.Mvc;
using Ecommerce.Models;
using System.Collections.Generic;
using System.Linq;

namespace Ecommerce.Controllers
{
    public class ProductsController : Controller
    {
        private readonly List<Product> _products;

        public ProductsController(List<Product> products)
        {
            _products = products;
        }

        public IActionResult Index()
        {
            ViewData["Message"] = "Browse all products here!";
            ViewData["Products"] = _products;
            return View();
        }

        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                ViewData["Message"] = $"Product with ID {id} not found.";
                return View();
            }

            ViewData["Category"] = product.Category;
            ViewData["ProductId"] = product.Id;
            ViewData["ProductName"] = product.Name;
            ViewData["Price"] = product.Price;
            ViewData["Message"] = $"Product details for {product.Name} in {product.Category}";
            return View();
        }

        public IActionResult Filter(string category, string priceRange)
        {
            var range = priceRange.Split('-');
            decimal minPrice = decimal.Parse(range[0]);
            decimal maxPrice = decimal.Parse(range[1]);

            var filtered = _products
                .Where(p => p.Category.ToLower() == category.ToLower() && p.Price >= minPrice && p.Price <= maxPrice)
                .ToList();

            ViewData["Category"] = category;
            ViewData["PriceRange"] = priceRange;
            ViewData["Products"] = filtered;
            ViewData["Message"] = $"Showing {category} products in {priceRange} price range.";
            return View();
        }
    }
}
