using System;

namespace Able_Tailor_ERP_System.Models
{
    public class Measurement
    {
        public int MeasurementId { get; set; }
        public int UserId { get; set; }
        public int CustomerId { get; set; }

        // Shirt Measurements
        public decimal ShirtLength { get; set; }
        public decimal SleeveLength { get; set; }
        public decimal Shoulder { get; set; }
        public decimal Chest { get; set; }
        public decimal Waist { get; set; }
        public decimal Neck { get; set; }

        // Pant Measurements
        public decimal PantLength { get; set; }
        public decimal PantWaist { get; set; }
        public decimal Hip { get; set; }
        public decimal Thigh { get; set; }
        public decimal Knee { get; set; }
        public decimal Bottom { get; set; }
    }
}
