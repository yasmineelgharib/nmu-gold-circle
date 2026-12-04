using System;

namespace SmartGameyaWinForms.Models
{
    public class EmergencyRequest
    {
        public int RequestId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public int UrgencyLevel { get; set; }
        public DateTime RequestedAt { get; set; }

        public override string ToString()
        {
            return $"[Urgency {UrgencyLevel}/10] {MemberName}: {Category}";
        }
    }
}
