using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    public class MsProduct : AuditableEntity
    {
        [Key] // <- biar EF yakin ini PK
        public string IdProduct { get; set; } = default!;

        public string IdUserSeller { get; set; } = default!;
        public MsUserSeller? UserSeller { get; set; }

        public string ProductName { get; set; } = default!;
        public string ProductDesc { get; set; } = default!;

        public string IdCategory { get; set; } = default!;
        public LtCategory? Category { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public decimal DiscountProduct { get; set; }

        public int Qty { get; set; }

        public ICollection<TrProductImages>? Images { get; set; }
        public ICollection<TrBuyerTransactionDetail>? TransactionDetails { get; set; }
        public ICollection<TrBuyerCart>? Carts { get; set; }
    }
}