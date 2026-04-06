using System;

namespace Able_Tailor_ERP_System.Models
{
    public class Income
    {
        public int IncomeId { get; set; }
        public DateTime Date { get; set; }
        public string Source { get; set; }
        public decimal Amount { get; set; }
    }
}
