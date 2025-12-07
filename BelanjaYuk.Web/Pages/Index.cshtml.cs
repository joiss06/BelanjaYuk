using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;

namespace BelanjaYuk.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }

        public List<MsProduct> LatestProducts { get; set; } = new();

        // ✅ data buat chart
        public Dictionary<string, int> ProductPerCategory { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");

            try
            {
                // Ambil user
                var users = await client.GetFromJsonAsync<List<MsUser>>("user");
                TotalUsers = users?.Count ?? 0;

                // Ambil produk
                var products = await client.GetFromJsonAsync<List<MsProduct>>("product");
                TotalProducts = products?.Count ?? 0;

                // Ambil produk terbaru
                LatestProducts = products?
                    .OrderByDescending(p => p.IdProduct)
                    .Take(5)
                    .ToList() ?? new();

                // ✅ Hitung produk per kategori
                if (products != null)
                {
                    ProductPerCategory = products
                        .GroupBy(p => p.Category)
                        .ToDictionary(g => g.Key ?? "Unknown", g => g.Count());
                }
            }
            catch (HttpRequestException ex)
            {
                // Handle HTTP-specific errors (like 404 Not Found)
                Console.WriteLine($"HTTP request failed: {ex.Message}");
                TotalUsers = 0;
                TotalProducts = 0;
                LatestProducts = new();
                ProductPerCategory = new();
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"An error occurred: {ex.Message}");
                TotalUsers = 0;
                TotalProducts = 0;
                LatestProducts = new();
                ProductPerCategory = new();
            }
        }
    }
}