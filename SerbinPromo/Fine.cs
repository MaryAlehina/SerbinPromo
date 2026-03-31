using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerbinPromo
{
    public class Fine
    {
        public int Id { get; set; }
        public string PromoterLogin { get; set; }
        public string PromoterName { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public DateTime Date { get; set; }
        public string IssuedBy { get; set; } // Supervisor or Admin login
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public string PromotionName { get; set; }

        public Fine()
        {
            Date = DateTime.Now;
            IsPaid = false;
        }
    }
}