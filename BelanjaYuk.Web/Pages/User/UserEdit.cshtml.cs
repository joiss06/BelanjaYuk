using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using BelanjaYuk.Web.Models;

namespace BelanjaYuk.Web.Pages.User
{
    public class UserEditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public MsUser InputUser { get; set; } = new();

        public UserEditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToPage("/User/UserList");

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var user = await client.GetFromJsonAsync<MsUser>($"user/{id}");

            if (user == null)
                return RedirectToPage("/User/UserList");

            InputUser = user;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");

            var response = await client.PutAsJsonAsync($"user/{InputUser.IdUser}", InputUser);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Data user berhasil diperbarui!";
                return RedirectToPage("/User/UserList");
            }
            TempData["ErrorMessage"] = "Gagal memperbarui user.";
            return RedirectToPage("/User/UserList");
        }
    }
}