using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;

namespace BelanjaYuk.Web.Pages.Product
{
    public class ProductEditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        [BindProperty]
        public MsProduct InputProduct { get; set; } = new();

        public ProductEditModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task OnGetAsync(string id)
        {
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.GetAsync($"product/{id}");
            if (response.IsSuccessStatusCode)
                InputProduct = await response.Content.ReadFromJsonAsync<MsProduct>() ?? new();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var role = _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
            if (role != "Seller")
            {
                TempData["ErrorMessage"] = "Akses ditolak. Hanya seller yang bisa mengedit produk.";
                return RedirectToPage("/Product/ProductList");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Form tidak valid. Periksa kembali input kamu.";
                return Page();
            }
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.PutAsJsonAsync($"product/{InputProduct.IdProduct}", InputProduct);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Produk berhasil diperbarui!";
                return RedirectToPage("/Product/ProductList");
            }

            TempData["ErrorMessage"] = "Gagal memperbarui produk.";
            return RedirectToPage("/Product/ProductList");
        }
    }
}