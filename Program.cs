using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Ecommerce.Models;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Add MVC
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache(); // Required for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// In-memory product list
builder.Services.AddSingleton<List<Product>>(new List<Product>
{
    new Product { Id = 101, Name = "Smartphone", Category = "Electronics", Price = 299 },
    new Product { Id = 102, Name = "Laptop", Category = "Electronics", Price = 899 },
    new Product { Id = 201, Name = "T-Shirt", Category = "Clothing", Price = 25 },
    new Product { Id = 202, Name = "Jeans", Category = "Clothing", Price = 50 },
    new Product { Id = 301, Name = "Coffee Maker", Category = "Home Appliances", Price = 75 }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Explicitly map routes
app.MapControllerRoute(
    name: "products_index",
    pattern: "products",
    defaults: new { controller = "Products", action = "Index" }
);

app.MapControllerRoute(
    name: "products_details",
    pattern: "products/category/{id}",
    defaults: new { controller = "Products", action = "Details" }
);

app.MapControllerRoute(
    name: "products_filter",
    pattern: "products/filter/{category}/{priceRange}",
    defaults: new { controller = "Products", action = "Filter" }
);

app.MapControllerRoute(
    name: "cart_index",
    pattern: "cart",
    defaults: new { controller = "Cart", action = "Index" }
);

app.MapControllerRoute(
    name: "cart_checkout",
    pattern: "cart/checkout",
    defaults: new { controller = "Cart", action = "Checkout" }
);

app.MapControllerRoute(
    name: "user_login",
    pattern: "user/login",
    defaults: new { controller = "User", action = "Login" }
);

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}"
);

app.Run();
