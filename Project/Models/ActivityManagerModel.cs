using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Project.Models
{
    [Table("ActivityManagers")]
    public class ActivityManagerModel
    {
        [Key]
        public int ActivityManagerId { get; set; }

        [Required(ErrorMessage = "กรุณากรอก Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "กรุณากรอก Password")]
        public string Password { get; set; }

        [BindNever]
        [NotMapped]
        public ICollection<ActivityModel> Activities { get; set; } = new List<ActivityModel>();
    }
}