using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using BelanjaYuk.Web.Models;

namespace BelanjaYuk.Web.Pages.User
{
    public class UserListModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public List<MsUser>? Users { get; set; }

        public UserListModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            Users = await client.GetFromJsonAsync<List<MsUser>>("user");
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToPage();

            var client = _httpClientFactory.CreateClient("BelanjaYukApi");
            var response = await client.DeleteAsync($"user/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "User berhasil dihapus!";
                return RedirectToPage();
            }
            TempData["ErrorMessage"] = "Gagal menghapus user.";
            return RedirectToPage();
        }
    }
}