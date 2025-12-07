using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    public class TrBuyerTransactionDetail : AuditableEntity
    {
        [Key]
        public string IdBuyerTransactionDetail { get; set; } = default!;

        public string IdBuyerTransaction { get; set; } = default!;
        public TrBuyerTransaction? BuyerTransaction { get; set; }

        public string IdProduct { get; set; } = default!;
        public MsProduct? Product { get; set; }

        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceProduct { get; set; }

        public decimal DiscountProduct { get; set; }

        public int? Rating { get; set; }
        public string? RatingComment { get; set; }
    }
}