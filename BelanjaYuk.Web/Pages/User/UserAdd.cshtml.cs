using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using BelanjaYuk.Web.Models; // ✅ tambahkan ini

namespace BelanjaYuk.Web.Pages.User
{
    public class UserAddModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public MsUser InputUser { get; set; } = new();

        public UserAddModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.PostAsJsonAsync("user", InputUser);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "User berhasil ditambahkan!";
                return RedirectToPage("/User/UserList");
            }
            TempData["ErrorMessage"] = "Gagal menambahkan user.";
            return RedirectToPage("/User/UserList");
        }
    }
}