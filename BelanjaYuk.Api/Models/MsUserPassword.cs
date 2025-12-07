using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    public class MsUserPassword : AuditableEntity
    {
        [Key]
        public string IdUserPassword { get; set; } = default!;

        [ForeignKey(nameof(User))]
        public string IdUser { get; set; } = default!;
        public MsUser? User { get; set; }

        public string PasswordHash { get; set; } = default!;
    }
}