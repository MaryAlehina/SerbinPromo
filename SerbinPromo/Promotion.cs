using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerbinPromo
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } // Active, Completed, Cancelled
        public string CreatedBy { get; set; } // Supervisor login
        public DateTime CreatedDate { get; set; }
        public int RequiredPromoters { get; set; }
        public decimal Budget { get; set; }

        public Promotion()
        {
            CreatedDate = DateTime.Now;
            Status = "Active";
        }
    }
}