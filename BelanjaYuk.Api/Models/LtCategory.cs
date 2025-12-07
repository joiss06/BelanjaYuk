using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // penting!

namespace BelanjaYuk.Api.Models
{
    public class LtCategory : AuditableEntity
    {
        [Key] // ← kasih atribut ini biar EF yakin ini primary key
        public string IdCategory { get; set; } = default!;

        public string CategoryName { get; set; } = default!;

        public ICollection<MsProduct>? Products { get; set; }
    }
}