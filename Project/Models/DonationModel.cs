using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class DonationModel
    {
        [Key]
        public int DonationId { get; set; }

        public double? DonationAmount { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? DonationDate { get; set; }

        // ✅ เปลี่ยนเป็น nullable หรือกำหนดค่า default
        public string? DonationItem { get; set; }

        // ✅ เปลี่ยนเป็น nullable
        public string? ProofOfTransfer { get; set; }

        public string? DonationCertificate { get; set; }

        // ✅ เปลี่ยนเป็น nullable
        public string? TaxCertificate { get; set; }

        public int? ActivityId { get; set; }

        [ForeignKey("ActivityId")]
        public virtual ActivityModel? Activity { get; set; }

        public int? DonatorId { get; set; }

        [ForeignKey("DonatorId")]
        public virtual DonatorModel? Donator { get; set; }

        public virtual ICollection<DonationImageModel> DonationImages { get; set; } = new List<DonationImageModel>();
    }
}