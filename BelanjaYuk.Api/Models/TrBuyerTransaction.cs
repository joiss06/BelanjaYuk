using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    public class TrBuyerTransaction : AuditableEntity
    {
        [Key]
        public string IdBuyerTransaction { get; set; } = default!;

        public string IdUser { get; set; } = default!;
        public MsUser? User { get; set; }

        public string IdPayment { get; set; } = default!;
        public LtPayment? Payment { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalPrice { get; set; }

        public int? Rating { get; set; }
        public string? RatingComment { get; set; }

        public ICollection<TrBuyerTransactionDetail>? Details { get; set; }
    }
}