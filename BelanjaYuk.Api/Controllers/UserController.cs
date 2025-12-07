using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using System.Security.Cryptography;
using System.Text;

namespace BelanjaYuk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 GET ALL USERS
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsUser>>> GetUsers()
        {
            var users = await _context.MsUsers.ToListAsync();
            return Ok(users);
        }

        // 🔹 REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isExist = await _context.MsUsers.AnyAsync(u =>
                u.Email == request.Email || u.PhoneNumber == request.PhoneNumber || u.UserName == request.UserName);

            if (isExist)
                return Conflict(new { message = "Email / Nomor HP / Username sudah terdaftar." });

            // Memisahkan first name dan last name dari full name
            string[] nameParts = request.FullName.Trim().Split(' ');
            string firstName = nameParts[0];
            string lastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";

            var newUser = new MsUser
            {
                IdUser = Guid.NewGuid().ToString(),
                UserName = request.UserName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Firstname = firstName,
                LastName = lastName,
                PasswordHash = HashPassword(request.Password),
                Role = "Buyer",
                DOB = request.DOB,
                IdGender = request.IdGender
            };

            _context.MsUsers.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registrasi berhasil!", userId = newUser.IdUser });
        }

        // 🔹 LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.MsUsers
                .FirstOrDefaultAsync(u =>
                    u.Email == request.EmailOrPhone || u.PhoneNumber == request.EmailOrPhone);

            if (user == null)
                return NotFound(new { message = "Email atau nomor HP tidak ditemukan." });

            var hashed = HashPassword(request.Password);
            if (user.PasswordHash != hashed)
                return BadRequest(new { message = "Kata sandi salah." });

            return Ok(new
            {
                message = "Login berhasil!",
                user = new
                {
                    user.IdUser,
                    FullName = $"{user.Firstname} {user.LastName}".Trim(),
                    user.UserName,
                    user.Email,
                    user.Role
                }
            });
        }

        // 🔹 GET USER BY ID (optional)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _context.MsUsers.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User tidak ditemukan." });

            return Ok(user);
        }

        // 🔒 Utility: Hash password pakai SHA256
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // DTO buat request login
        public class LoginRequest
        {
            public string EmailOrPhone { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
    }
}
