using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BelanjaYuk.Web.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;

namespace BelanjaYuk.Web.Pages.Product
{
    public class ProductAddModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        [BindProperty]
        public MsProduct InputProduct { get; set; } = new();

        [BindProperty]
        public IFormFile? ProductImage { get; set; }

        public ProductAddModel(IHttpClientFactory httpClientFactory, IWebHostEnvironment environment, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
        }
        

        public async Task<IActionResult> OnPostAsync()
        {
            var role = _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
            if (role != "Seller")
            {
                TempData["ErrorMessage"] = "Akses ditolak. Hanya seller yang bisa menambah produk.";
                return RedirectToPage("/Product/ProductList");
            }

            if (!ModelState.IsValid)
                return Page();

            if (ProductImage != null)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(ProductImage.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProductImage.CopyToAsync(stream);
                }

                InputProduct.ImageUrl = fileName;
            }
            
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.PostAsJsonAsync("product", InputProduct);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Produk berhasil ditambahkan!";
                return RedirectToPage("/Product/ProductList");
            }

            TempData["ErrorMessage"] = "Gagal menambahkan produk.";
            return RedirectToPage("/Product/ProductList");
        }
    }
}