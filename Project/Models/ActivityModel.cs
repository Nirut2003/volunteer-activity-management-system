using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class ActivityModel
    {
        [Key]
        public int ActivityId { get; set; }

        [Required(ErrorMessage = "ชื่อกิจกรรมห้ามว่าง")]
        [StringLength(255)]
        public string ActivityName { get; set; }

        [StringLength(1000)]
        public string ActivityDetail { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime SubmissionDeadline { get; set; }

        [StringLength(500)]
        public string ActivityLocation { get; set; }

        [StringLength(100)]
        public string DonationType { get; set; }

        [StringLength(500)]
        public string DonationDetail { get; set; }

        // ✅ แก้ไข: เปลี่ยน ArrayList เป็น ICollection<ActivityImage> เพื่อให้ EF Core ทำงานได้
        public virtual ICollection<ActivityImage> ActivityImages { get; set; } = new List<ActivityImage>();
        public virtual ICollection<NewsModel> NewsList { get; set; } = new List<NewsModel>();
        public virtual ICollection<AttendeeModel> Attendees { get; set; } = new List<AttendeeModel>();
        public virtual ICollection<DonationModel> ActivityDonations { get; set; } = new List<DonationModel>();

        [Required]
        public int ActivityManagerId { get; set; }

        [ForeignKey("ActivityManagerId")]
        public virtual ActivityManagerModel ActivityManager { get; set; }
        [NotMapped]
        public List<IFormFile>? UploadedImages { get; set; }

        public ActivityModel() { }
    }
}