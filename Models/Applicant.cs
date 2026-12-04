using System;

namespace SmartGameyaWinForms.Models
{
    public class Applicant
    {
        public int ApplicantId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public decimal RequestedShareEgp { get; set; }
        public DateTime AppliedAt { get; set; }
        public string Notes { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{FullName} ({PhoneNumber}) - {RequestedShareEgp:N0} EGP";
        }
    }
}
