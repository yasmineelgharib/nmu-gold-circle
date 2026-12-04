using System;

namespace SmartGameyaWinForms.Models
{
    public enum AdminActionType
    {
        TogglePayment,
        AdvanceCycle,
        GrantEmergencyPayout,
        AddEmergencyRequest,
        AddMember,
        PromoteFromWaitlist
    }

    public class ActionLog
    {
        public string ActionId { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        public AdminActionType ActionType { get; set; }
        public string Summary { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public int? AffectedMemberId { get; set; }
        public bool? PreviousPaidState { get; set; }
        public bool? PreviousReceivedPayoutState { get; set; }
        public bool? PreviousEmergencyFlag { get; set; }
        public int? PreviousCycleMonth { get; set; }
        public int? PreviousPointerMemberId { get; set; }
        public int? PreviousOverrideMemberId { get; set; }
        public EmergencyRequest? RemovedEmergencyRequest { get; set; }
        public Applicant? PromotedApplicant { get; set; }
    }
}
