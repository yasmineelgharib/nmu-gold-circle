using System;
using System.Collections.Generic;

namespace SmartGameyaWinForms.Models
{
    public class PaymentRecord
    {
        public int CycleMonth { get; set; }
        public string MonthLabel { get; set; } = string.Empty;
        public decimal AmountEgp { get; set; }
        public DateTime PaidAt { get; set; }
        public string Note { get; set; } = string.Empty;
    }

    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string RoleNote { get; set; } = string.Empty;
        public decimal MonthlyShareEgp { get; set; }
        public int RotationSlot { get; set; }
        public bool HasPaidCurrentMonth { get; set; }
        public bool HasReceivedPayout { get; set; }
        public bool IsEmergencyPrioritized { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime JoinedDate { get; set; }
        public List<PaymentRecord> PaymentHistory { get; set; } = new List<PaymentRecord>();

        public decimal TotalContributed
        {
            get
            {
                decimal total = 0;
                foreach (var record in PaymentHistory)
                {
                    total += record.AmountEgp;
                }
                return total;
            }
        }

        public override string ToString()
        {
            return $"#{MemberId} - {FullName} ({PhoneNumber})";
        }
    }
}
