using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Json;

namespace BelanjaYuk.Web.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        
        public RegisterInput Input { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (Input.Password != Input.ConfirmPassword)
            {
                ErrorMessage = "Kata sandi tidak sama.";
                return Page();
            }

            using var client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:5013/api/"); // Ganti sesuai port API kamu

            // Create the registration request object
            var registrationRequest = new
            {
                FullName = Input.FullName,
                UserName = Input.UserName,
                Email = Input.Email,
                Password = Input.Password,
                PhoneNumber = Input.PhoneNumber,
                DOB = Input.DOB,
                IdGender = Input.IdGender,
                Address = Input.Address == null ? null : new
                {
                    FullAddress = Input.Address.FullAddress,
                    PostalCode = Input.Address.PostalCode,
                    Province = Input.Address.Province,
                    City = Input.Address.City,
                    District = Input.Address.District
                }
            };

            var response = await client.PostAsJsonAsync("user/register", registrationRequest);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registrasi berhasil! Silakan login dengan akun Anda.";
                return RedirectToPage("/Auth/Login");
            }
            else
            {
        // Baca pesan error dari API
                var error = await response.Content.ReadAsStringAsync();
                ErrorMessage = $"Registrasi gagal: {error}";
                return Page();
            }
        }

        public class RegisterInput
        {
            [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
            [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Nama hanya boleh huruf dan spasi.")]
            [MaxLength(100, ErrorMessage = "Nama terlalu panjang.")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Username wajib diisi.")]
            [StringLength(30, MinimumLength = 5, ErrorMessage = "Username harus 5-30 karakter.")]
            [RegularExpression(@"^[a-z0-9_]+$", ErrorMessage = "Username hanya boleh huruf kecil, angka, dan tanda baca underscore.")]
            public string UserName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email wajib diisi.")]
            [EmailAddress(ErrorMessage = "Format email tidak valid.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Nomor HP wajib diisi.")]
            [RegularExpression(@"^(08|\+628)[0-9]{8,13}$", ErrorMessage = "Format nomor HP tidak valid. Gunakan format 08/+628 dan panjang 10-15 digit.")]
            public string PhoneNumber { get; set; } = string.Empty;

            [Required(ErrorMessage = "Kata sandi wajib diisi.")]
            [MinLength(8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", 
                ErrorMessage = "Kata sandi harus mengandung huruf besar, kecil, angka, dan simbol.")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Konfirmasi kata sandi wajib diisi.")]
            [Compare("Password", ErrorMessage = "Konfirmasi kata sandi tidak sama.")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
            [DataType(DataType.Date)]
            public DateTime DOB { get; set; }

            [Required(ErrorMessage = "Jenis kelamin wajib diisi.")]
            public string IdGender { get; set; } = string.Empty;  // Changed to match API

            public AddressInput? Address { get; set; }
        }

        public class AddressInput
        {
            [MinLength(10, ErrorMessage = "Alamat minimal 10 karakter.")]
            public string? FullAddress { get; set; }

            [RegularExpression(@"^\d{5}$", ErrorMessage = "Kode pos harus 5 digit angka.")]
            public string? PostalCode { get; set; }

            [Required(ErrorMessage = "Provinsi wajib diisi.")]
            public string? Province { get; set; }

            [Required(ErrorMessage = "Kota/Kabupaten wajib diisi.")]
            public string? City { get; set; }

            [Required(ErrorMessage = "Kecamatan wajib diisi.")]
            public string? District { get; set; }
        }
    }
}
