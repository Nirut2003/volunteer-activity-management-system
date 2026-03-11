using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class DonationImageModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ✅ เพิ่มบรรทัดนี้
        public int DonationImageId { get; set; }

        [StringLength(500)] // ✅ ลบ Required ออก
        public string ImageUrl { get; set; }

        [Required]
        public int DonationId { get; set; }

        [ForeignKey("DonationId")]
        public virtual DonationModel? Donation { get; set; }
    }
}