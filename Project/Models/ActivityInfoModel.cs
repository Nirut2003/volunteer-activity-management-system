using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Project.Models
{
    [Table("activityInfo")]
    public class ActivityInfoModel
    {
        [Key]
        [Column("info_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InfoId { get; set; }

        [Required]
        [Column("info_detail")]
        [StringLength(255)]
        public string InfoDetail { get; set; } = string.Empty;

        [Required]
        [Column("info_file")]
        [StringLength(255)]
        public string InfoFile { get; set; } = string.Empty;

        [Required]
        [Column("activity_id")]
        public int ActivityId { get; set; }

        // Navigation Property
        [ForeignKey("ActivityId")]
        [ValidateNever]
        public virtual ActivityModel Activity { get; set; } = null!;
    }
}