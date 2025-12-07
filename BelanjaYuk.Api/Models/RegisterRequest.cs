using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class AddressRequest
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

    public class AgeValidationAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public AgeValidationAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfBirth)
            {
                if (dateOfBirth > DateTime.Today)
                {
                    return new ValidationResult("Tanggal lahir tidak boleh lebih dari hari ini.");
                }

                var age = DateTime.Today.Year - dateOfBirth.Year;
                if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                {
                    age--;
                }

                if (age < _minimumAge)
                {
                    return new ValidationResult($"Umur minimal {_minimumAge} tahun.");
                }
            }

            return ValidationResult.Success;
        }
    }

    public class RegisterRequest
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
        [AgeValidation(13, ErrorMessage = "Umur minimal 13 tahun.")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Jenis kelamin wajib diisi.")]
        public string IdGender { get; set; } = string.Empty;

        // Alamat (Opsional)
        public AddressRequest? Address { get; set; }
    }
}