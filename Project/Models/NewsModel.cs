using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace Project.Models
{
    public class NewsModel
    {
        [Key]
        public int NewsId { get; set; }

        [Required]
        public string NewsTitle { get; set; }

        public string NewsContent { get; set; }

        public DateTime NewsDate { get; set; }

        public string NewsType { get; set; }

        // -------------------------
        // MANY TO ONE: News → Activity
        // -------------------------
        [Required]
        public int ActivityId { get; set; }   // FK

        [ForeignKey("ActivityId")]
        public ActivityModel Activity { get; set; }

        public virtual ICollection<NewsImage> NewsImages { get; set; } = new List<NewsImage>(); // ✅ เปลี่ยน List เป็น ICollection
    }

}
