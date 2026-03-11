using System.Collections.Generic;

namespace Project.Models
{
    public class DonationItemViewModel
    {
        public DonationItemViewModel()
        {
            Activities = new List<ActivityModel>();
            Donations = new List<DonationModel>();
        }

        // รายการกิจกรรมทั้งหมดสำหรับ Dropdown
        public List<ActivityModel> Activities { get; set; }

        // รายการการบริจาคสิ่งของที่กรองตามกิจกรรมที่เลือก
        public List<DonationModel> Donations { get; set; }

        // ID ของกิจกรรมที่เลือก
        public int? SelectedActivityId { get; set; }
    }
}