using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // wajib
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    public class MsUser : AuditableEntity
    {
        [Key] // <— kasih tau EF kalau ini Primary Key
        public string IdUser { get; set; } = default!;

        [Required, MaxLength(100)]
        public string UserName { get; set; } = default!;
        
        [Required, MaxLength(50)]
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Firstname { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string Role { get; set; } = "Buyer";
        public DateTime? DOB { get; set; }

        [NotMapped]
        public string FullName => $"{Firstname} {LastName}".Trim();

        // FK ke LtGender
        public string? IdGender { get; set; }
        public LtGender? Gender { get; set; }

        // Relasi ke tabel lain
        public MsUserPassword? UserPassword { get; set; }
        public ICollection<MsUserSeller>? Sellers { get; set; }
        public ICollection<TrBuyerCart>? Carts { get; set; }
        public ICollection<TrBuyerTransaction>? Transactions { get; set; }
        public ICollection<TrHomeAddress>? HomeAddresses { get; set; }
    }
}