using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class DonatorModel
    {
        [Key]
        public int DonatorId { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string TaxId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public List<DonationModel> Donations { get; set; } = new List<DonationModel>();
    }
}