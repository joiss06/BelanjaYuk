using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Web.Pages.Product
{
    public class ProductListModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<MsProduct> Products { get; set; } = new();

        public ProductListModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.GetAsync("product");
            if (response.IsSuccessStatusCode)
                Products = await response.Content.ReadFromJsonAsync<List<MsProduct>>() ?? new();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.DeleteAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
                TempData["SuccessMessage"] = "Produk berhasil dihapus!";
            else
                TempData["ErrorMessage"] = "Gagal menghapus produk.";

            return RedirectToPage();
        }
    }
}