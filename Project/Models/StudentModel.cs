using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Project.Models
{
    public class StudentModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }

        [ValidateNever]
        [StringLength(100)]
        public string Name { get; set; }

        [ValidateNever]
        [StringLength(100)]
        public string Surname { get; set; }

        // ใช้สำหรับ Login
        [Required(ErrorMessage = "กรุณาระบุ Username")]
        [StringLength(50)]
        public string Username { get; set; }

        // ใช้สำหรับ Login
        [Required(ErrorMessage = "กรุณาระบุ Password")]
        [StringLength(255)]
        public string Password { get; set; }

        [ValidateNever]
        public int Year { get; set; }

        [ValidateNever]
        public List<AttendeeModel> Attendees { get; set; }
    }
}
