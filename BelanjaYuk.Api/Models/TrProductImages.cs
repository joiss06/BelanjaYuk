using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class TrProductImages : AuditableEntity
    {
        [Key]
        public string IdProductImages { get; set; } = default!;

        public string IdProduct { get; set; } = default!;
        public MsProduct? Product { get; set; }

        public string ProductImage { get; set; } = default!; // bisa URL / base64
    }
}