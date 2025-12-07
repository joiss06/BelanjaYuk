using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Json;

namespace BelanjaYuk.Web.Pages.Auth
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginInput Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
            // kalau udah login, redirect aja ke homepage
            if (HttpContext.Session.GetString("UserSession") != null)
                Response.Redirect("/Index");
        }

        public async Task<IActionResult> OnPost()
        {
            
            if (!ModelState.IsValid)
                return Page();

            using var client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:5013/api/"); // Ganti sesuai port API kamu

    // Kirim data login ke API
            var response = await client.PostAsJsonAsync("user/login", Input);

            if (response.IsSuccessStatusCode)
            {
        // Ambil data user dari API
                var json = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<UserResponse>(json);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserSession", JsonSerializer.Serialize(user));
                    HttpContext.Session.SetString("UserRole", user.Role ?? "User");

                    if (Input.RememberMe)
                    {
                        Response.Cookies.Append("RememberMe", user.Email ?? "", new CookieOptions
                            {
                            Expires = DateTimeOffset.UtcNow.AddDays(7)
                            });
                    }
                    return RedirectToPage("/Index");
                }
                else
                {
                    ErrorMessage = "Login gagal: respons dari server tidak valid.";
                    return Page();
                }
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                ErrorMessage = $"Login gagal: {error}";
                return Page();
            }
        }

        public class LoginInput
        {
            [Required(ErrorMessage = "Email atau nomor HP wajib diisi.")]
            public string EmailOrPhone { get; set; } = string.Empty;

            [Required(ErrorMessage = "Kata sandi wajib diisi.")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            public bool RememberMe { get; set; }
        }

        public class UserResponse
        {
            public string? Email { get; set; }
            public string? PhoneNumber { get; set; }
            public string? Role { get; set; }
            public string? FullName { get; set; }
}
    }
}