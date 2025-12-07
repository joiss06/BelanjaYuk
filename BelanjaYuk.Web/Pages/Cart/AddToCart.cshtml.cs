using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace BelanjaYuk.Web.Pages.Cart
{
    public class AddToCartModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "ShoppingCart";

        public AddToCartModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var cartJson = session?.GetString(CartSessionKey);
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<MsProduct>()
                : JsonSerializer.Deserialize<List<MsProduct>>(cartJson) ?? new();

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var product = await client.GetFromJsonAsync<MsProduct>($"product/{id}");

            if (product != null)
            {
                cart.Add(product);
                session?.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
            }

            TempData["SuccessMessage"] = "Produk ditambahkan ke keranjang!";
            return RedirectToPage("/Product/ProductList");
        }
    }
}