using System;

namespace Able_Tailor_ERP_System.Models
{
    public class Measurement
    {
        public int MeasurementId { get; set; }
        public int CustomerId { get; set; }
        public decimal TopLength { get; set; }
        public decimal BottomLength { get; set; }
        public decimal Shoulder { get; set; }
        public decimal Chest { get; set; }
        public decimal Waist { get; set; }
    }
}
