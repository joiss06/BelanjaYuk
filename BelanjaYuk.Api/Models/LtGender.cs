using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // penting banget!

namespace BelanjaYuk.Api.Models
{
    public class LtGender : AuditableEntity
    {
        [Key] // biar EF tau ini PK
        public string IdGender { get; set; } = default!;

        public string GenderName { get; set; } = default!;

        // relasi ke MsUser (optional)
        public ICollection<MsUser>? Users { get; set; }
    }
}