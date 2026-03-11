using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class NewsImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ⭐ เพิ่มบรรทัดนี้
        public int NewsImageId { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        [Required]
        public int NewsId { get; set; }

        // Navigation Property
        [ForeignKey("NewsId")]
        public virtual NewsModel? News { get; set; }
    }
}