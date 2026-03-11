using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Project.Models
{
    public class DonationViewModel
    {
        public DonationViewModel()
        {
            Donation = new DonationModel();
            Donator = new DonatorModel();
            ActivityList = new List<SelectListItem>();
            ProofOfTransfer = new List<IFormFile>();
        }

        public DonationModel Donation { get; set; }
        public DonatorModel Donator { get; set; }
        public int? ActivityId { get; set; }             // optional
        public List<IFormFile> ProofOfTransfer { get; set; }  // optional
        public List<SelectListItem> ActivityList { get; set; }
    }
}