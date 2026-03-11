using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    [Table("Attendee")] // ต้องตรงกับชื่อตารางจริงใน Database (ถ้าเป็น Attendees ก็แก้เป็น Attendees)
    public class AttendeeModel
    {
        // ❌ ไม่ต้องใส่ [Key] ตรงนี้ เพราะเรากำหนดใน DbContext แล้วว่าเป็น Composite Key
        // public int AttendeeId { get; set; }  <-- ลบทิ้ง หรือคอมเมนต์ไว้ก็ได้ครับ

        // ส่วนประกอบของ Key
        public int ActivityId { get; set; }
        public int StudentId { get; set; }

        public DateTime AttendeeDate { get; set; }

        [StringLength(50)]
        public string AttendeeStatus { get; set; }

        // Relationship (ความสัมพันธ์)
        [ForeignKey("ActivityId")]
        public virtual ActivityModel Activity { get; set; }

        [ForeignKey("StudentId")]
        public virtual StudentModel Student { get; set; }
    }
}