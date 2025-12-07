using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class MsUserSeller : AuditableEntity
    {
        [Key]
        public string IdUserSeller { get; set; } = default!;

        public string IdUser { get; set; } = default!;
        public MsUser? User { get; set; }

        public string SellerName { get; set; } = default!;
        public string SellerDesc { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string SellerCode { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        public ICollection<MsProduct>? Products { get; set; }
    }
}