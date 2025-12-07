using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;

namespace BelanjaYuk.Web.Pages.Product
{
    public class ProductDeleteModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        [BindProperty]
        public MsProduct InputProduct { get; set; } = new();

        public ProductDeleteModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ Load data produk untuk konfirmasi penghapusan
        public async Task<IActionResult> OnGetAsync(string id)
        {
            // 🔒 Role check
            var role = _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
            if (role != "Seller")
            {
                TempData["ErrorMessage"] = "Akses ditolak. Hanya seller yang bisa menghapus produk.";
                return RedirectToPage("/Product/ProductList");
            }

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var product = await client.GetFromJsonAsync<MsProduct>($"product/{id}");

            if (product == null)
            {
                TempData["ErrorMessage"] = "Produk tidak ditemukan.";
                return RedirectToPage("/Product/ProductList");
            }

            InputProduct = product;
            return Page();
        }

        // ✅ Proses hapus produk
        public async Task<IActionResult> OnPostAsync(string id)
        {
            // 🔒 Role check lagi (biar aman)
            var role = _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
            if (role != "Seller")
            {
                TempData["ErrorMessage"] = "Akses ditolak. Hanya seller yang bisa menghapus produk.";
                return RedirectToPage("/Product/ProductList");
            }

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.DeleteAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Produk berhasil dihapus!";
                return RedirectToPage("/Product/ProductList");
            }

            TempData["ErrorMessage"] = "Gagal menghapus produk.";
            return RedirectToPage("/Product/ProductList");
        }
    }
}