using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class TrBuyerCart : AuditableEntity
    {
        [Key]
        public string IdBuyerCart { get; set; } = default!;

        public string IdProduct { get; set; } = default!;
        public MsProduct? Product { get; set; }

        public string IdUser { get; set; } = default!;
        public MsUser? User { get; set; }

        public int Qty { get; set; }
    }
}