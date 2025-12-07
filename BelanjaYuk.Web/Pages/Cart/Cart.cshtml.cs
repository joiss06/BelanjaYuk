using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace BelanjaYuk.Web.Pages.Cart
{
    public class CartModel : PageModel
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "ShoppingCart";

        public List<MsProduct> CartItems { get; set; } = new();
        public decimal TotalPrice => CartItems.Sum(i => i.Price);

        public CartModel(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnGet()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var cartJson = session?.GetString(CartSessionKey);

            if (!string.IsNullOrEmpty(cartJson))
                CartItems = JsonSerializer.Deserialize<List<MsProduct>>(cartJson) ?? new();
        }

        public IActionResult OnPostRemove(string id)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var cartJson = session?.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson)) return RedirectToPage();

            var cart = JsonSerializer.Deserialize<List<MsProduct>>(cartJson) ?? new();
            var itemToRemove = cart.FirstOrDefault(p => p.IdProduct == id);

            if (itemToRemove != null)
                cart.Remove(itemToRemove);

            session?.SetString(CartSessionKey, JsonSerializer.Serialize(cart));

            return RedirectToPage();
        }

        public IActionResult OnPostCheckout()
        {
            _httpContextAccessor.HttpContext?.Session.Remove(CartSessionKey);
            TempData["SuccessMessage"] = "Checkout berhasil! (simulasi)";
            return RedirectToPage("/Cart/Cart");
        }
    }
}