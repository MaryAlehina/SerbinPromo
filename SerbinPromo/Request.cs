using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerbinPromo
{
    public class Request
    {
        public int Id { get; set; }
        public string PromoterLogin { get; set; }
        public string PromoterName { get; set; }
        public int PromotionId { get; set; }
        public string PromotionName { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public string Comments { get; set; }
        public string ReviewedBy { get; set; } // Supervisor login
        public DateTime? ReviewDate { get; set; }

        public Request()
        {
            RequestDate = DateTime.Now;
            Status = "Pending";
        }
    }
}