using System;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class TrHomeAddress : AuditableEntity
    {
        [Key]
        public string IdhomeAddress { get; set; } = default!;

        public string IdUser { get; set; } = default!;
        public MsUser? User { get; set; }

        public string Provinsi { get; set; } = default!;
        public string KotaKabupaten { get; set; } = default!;
        public string Kecamatan { get; set; } = default!;
        public string KodePos { get; set; } = default!;
        public string HomeAddressDesc { get; set; } = default!;
        public bool IsPrimaryAddress { get; set; }
    }
}