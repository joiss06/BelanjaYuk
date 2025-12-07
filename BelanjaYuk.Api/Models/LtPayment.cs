using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // wajib!

namespace BelanjaYuk.Api.Models
{
    public class LtPayment : AuditableEntity
    {
        [Key] // 👈 kasih tau EF ini Primary Key
        public string IdPayment { get; set; } = default!;

        public string PaymentName { get; set; } = default!;

        // relasi opsional
        public ICollection<TrBuyerTransaction>? Transactions { get; set; }
    }
}