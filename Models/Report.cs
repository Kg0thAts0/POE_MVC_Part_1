using System;

namespace POE_MVC_Part_1.Models
{
    public class Report
    {
        public int ClaimId { get; set; }
        public string LecturerName { get; set; }
        public string Month { get; set; }
        public int HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount => HoursWorked * HourlyRate;
        public string Status { get; set; }
        public DateTime ApprovedDate { get; set; }
    }
}
