using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class ActivityImage
    {
        [Key]
        public int Id { get; set; }

        public string ImageUrl { get; set; }

        public int ActivityId { get; set; }

        [ForeignKey("ActivityId")]
        public virtual ActivityModel Activity { get; set; }
    }
}