using System;
using System.Collections.Generic;
using System.Linq;
using SmartGameyaWinForms.DataStructures;
using SmartGameyaWinForms.Models;

namespace SmartGameyaWinForms.Services
{
    public class GameyaManager
    {
        public string GroupName { get; } = "NMU GOLD CIRCLE";
        public int MaxCapacity { get; set; } = 8;
        public int CurrentCycleMonth { get; private set; } = 1;
        public string CurrentMonthLabel => new DateTime(2026, ((CurrentCycleMonth - 1) % 12) + 1, 1).ToString("MMMM yyyy");

        public CircularLinkedList<Member> RotationList { get; } = new CircularLinkedList<Member>();
        public EmergencyPriorityQueue EmergencyQueue { get; } = new EmergencyPriorityQueue();
        public MemberLookupDirectory Directory { get; } = new MemberLookupDirectory();
        public UndoStack ActionHistory { get; } = new UndoStack();
        public WaitlistQueue Waitlist { get; } = new WaitlistQueue();

        public int? EmergencyOverrideMemberId { get; private set; }

        private int _nextMemberId = 109;
        private int _nextRequestId = 503;
        private int _nextApplicantId = 203;

        public GameyaManager()
        {
            SeedSampleData();
        }

        public Member? CurrentPayoutRecipient
        {
            get
            {
                if (EmergencyOverrideMemberId.HasValue)
                {
                    var emergencyMember = Directory.FindById(EmergencyOverrideMemberId.Value);
                    if (emergencyMember != null) return emergencyMember;
                }
                return RotationList.Current;
            }
        }

        public decimal MonthlyPotTarget => RotationList.GetAllInOrder().Sum(m => m.MonthlyShareEgp);

        public decimal TotalCollectedThisMonth =>
            RotationList.GetAllInOrder().Where(m => m.HasPaidCurrentMonth).Sum(m => m.MonthlyShareEgp);

        public int PendingPaymentsCount =>
            RotationList.GetAllInOrder().Count(m => !m.HasPaidCurrentMonth);

        public List<Member> GetAllMembers() => RotationList.GetAllInOrder();

        public string ToggleMemberPayment(int memberId)
        {
            var member = Directory.FindById(memberId);
            if (member == null) return "Member not found.";

            bool previousState = member.HasPaidCurrentMonth;
            member.HasPaidCurrentMonth = !previousState;

            if (member.HasPaidCurrentMonth)
            {
                member.PaymentHistory.Add(new PaymentRecord
                {
                    CycleMonth = CurrentCycleMonth,
                    MonthLabel = CurrentMonthLabel,
                    AmountEgp = member.MonthlyShareEgp,
                    PaidAt = DateTime.Now,
                    Note = $"Cycle {CurrentCycleMonth} Contribution"
                });
            }
            else
            {
                var lastMatch = member.PaymentHistory.LastOrDefault(p => p.CycleMonth == CurrentCycleMonth);
                if (lastMatch != null) member.PaymentHistory.Remove(lastMatch);
            }

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.TogglePayment,
                Summary = member.HasPaidCurrentMonth
                    ? $"Marked {member.FullName} as PAID ({member.MonthlyShareEgp:N0} EGP)"
                    : $"Reverted {member.FullName} payment to PENDING",
                AffectedMemberId = member.MemberId,
                PreviousPaidState = previousState
            });

            return member.HasPaidCurrentMonth
                ? $"Payment recorded for {member.FullName} ({member.MonthlyShareEgp:N0} EGP)."
                : $"Payment marked pending for {member.FullName}.";
        }

        public string AdvanceToNextMonth()
        {
            var currentRecipient = CurrentPayoutRecipient;
            if (currentRecipient == null) return "No members in rotation.";

            var previousPointerId = RotationList.Current?.MemberId;
            var previousCycle = CurrentCycleMonth;
            var previousOverride = EmergencyOverrideMemberId;
            var previousReceivedState = currentRecipient.HasReceivedPayout;

            currentRecipient.HasReceivedPayout = true;

            if (!EmergencyOverrideMemberId.HasValue)
            {
                RotationList.MoveNext();
            }
            else
            {
                EmergencyOverrideMemberId = null;
            }

            CurrentCycleMonth++;

            foreach (var m in RotationList.GetAllInOrder())
            {
                m.HasPaidCurrentMonth = false;
                m.DueDate = m.DueDate.AddMonths(1);
            }

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.AdvanceCycle,
                Summary = $"Advanced cycle from Month {previousCycle} to Month {CurrentCycleMonth} (Paid out: {currentRecipient.FullName})",
                AffectedMemberId = currentRecipient.MemberId,
                PreviousCycleMonth = previousCycle,
                PreviousPointerMemberId = previousPointerId,
                PreviousOverrideMemberId = previousOverride,
                PreviousReceivedPayoutState = previousReceivedState
            });

            return $"Cycle advanced to Month {CurrentCycleMonth} ({CurrentMonthLabel}). Current turn: {CurrentPayoutRecipient?.FullName}.";
        }

        public string SubmitEmergencyRequest(int memberId, string category, string reason, int urgencyLevel)
        {
            var member = Directory.FindById(memberId);
            if (member == null) return "Member not found.";

            urgencyLevel = Math.Clamp(urgencyLevel, 1, 10);
            var req = new EmergencyRequest
            {
                RequestId = _nextRequestId++,
                MemberId = member.MemberId,
                MemberName = member.FullName,
                Category = category,
                Reason = reason,
                UrgencyLevel = urgencyLevel,
                RequestedAt = DateTime.Now
            };

            EmergencyQueue.Enqueue(req);
            member.IsEmergencyPrioritized = true;

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.AddEmergencyRequest,
                Summary = $"Queued emergency for {member.FullName} (Urgency {urgencyLevel}/10)",
                AffectedMemberId = member.MemberId,
                RemovedEmergencyRequest = req
            });

            return $"Emergency request queued for {member.FullName} with priority {urgencyLevel}/10.";
        }

        public string GrantHighestPriorityEmergency()
        {
            var topRequest = EmergencyQueue.Dequeue();
            if (topRequest == null) return "No emergency requests in queue.";

            var member = Directory.FindById(topRequest.MemberId);
            if (member == null) return "Member for emergency request no longer exists.";

            var previousOverride = EmergencyOverrideMemberId;
            var previousFlag = member.IsEmergencyPrioritized;

            EmergencyOverrideMemberId = member.MemberId;
            member.IsEmergencyPrioritized = true;

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.GrantEmergencyPayout,
                Summary = $"Granted emergency payout priority to {member.FullName} (Urgency {topRequest.UrgencyLevel}/10)",
                AffectedMemberId = member.MemberId,
                PreviousOverrideMemberId = previousOverride,
                PreviousEmergencyFlag = previousFlag,
                RemovedEmergencyRequest = topRequest
            });

            return $"Emergency payout granted to {member.FullName}! Group rotation pointer remains intact.";
        }

        public (bool AddedToGroup, string Message) AddMemberOrWaitlist(string fullName, string phone, decimal shareEgp, string note = "")
        {
            if (RotationList.Count >= MaxCapacity)
            {
                var applicant = new Applicant
                {
                    ApplicantId = _nextApplicantId++,
                    FullName = fullName,
                    PhoneNumber = phone,
                    RequestedShareEgp = shareEgp,
                    AppliedAt = DateTime.Now,
                    Notes = string.IsNullOrWhiteSpace(note) ? "Group at full capacity" : note
                };
                Waitlist.Enqueue(applicant);
                return (false, $"Group is at max capacity ({MaxCapacity}). {fullName} added to FIFO Waitlist.");
            }

            var member = new Member
            {
                MemberId = _nextMemberId++,
                FullName = fullName,
                PhoneNumber = phone,
                MonthlyShareEgp = shareEgp,
                RotationSlot = RotationList.Count + 1,
                HasPaidCurrentMonth = false,
                HasReceivedPayout = false,
                DueDate = new DateTime(2026, ((CurrentCycleMonth - 1) % 12) + 1, 10),
                JoinedDate = DateTime.Now
            };

            RotationList.AddLast(member);
            Directory.AddOrUpdate(member);

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.AddMember,
                Summary = $"Added {member.FullName} (#{member.MemberId}) to NMU GOLD CIRCLE",
                AffectedMemberId = member.MemberId
            });

            return (true, $"{fullName} joined NMU GOLD CIRCLE at Slot #{member.RotationSlot}!");
        }

        public string PromoteNextFromWaitlist()
        {
            if (Waitlist.Count == 0) return "Waitlist is currently empty.";

            if (RotationList.Count >= MaxCapacity)
            {
                MaxCapacity++;
            }

            var applicant = Waitlist.Dequeue()!;
            var newMember = new Member
            {
                MemberId = _nextMemberId++,
                FullName = applicant.FullName,
                PhoneNumber = applicant.PhoneNumber,
                MonthlyShareEgp = applicant.RequestedShareEgp,
                RotationSlot = RotationList.Count + 1,
                HasPaidCurrentMonth = false,
                HasReceivedPayout = false,
                DueDate = new DateTime(2026, ((CurrentCycleMonth - 1) % 12) + 1, 10),
                JoinedDate = DateTime.Now
            };

            RotationList.AddLast(newMember);
            Directory.AddOrUpdate(newMember);

            ActionHistory.Push(new ActionLog
            {
                ActionType = AdminActionType.PromoteFromWaitlist,
                Summary = $"Promoted {applicant.FullName} from FIFO Waitlist into Slot #{newMember.RotationSlot}",
                AffectedMemberId = newMember.MemberId,
                PromotedApplicant = applicant
            });

            return $"Promoted {applicant.FullName} from Waitlist into Slot #{newMember.RotationSlot}!";
        }

        public string UndoLastAction()
        {
            var last = ActionHistory.Pop();
            if (last == null) return "Nothing to undo.";

            switch (last.ActionType)
            {
                case AdminActionType.TogglePayment:
                    if (last.AffectedMemberId.HasValue && last.PreviousPaidState.HasValue)
                    {
                        var member = Directory.FindById(last.AffectedMemberId.Value);
                        if (member != null)
                        {
                            member.HasPaidCurrentMonth = last.PreviousPaidState.Value;
                            if (!member.HasPaidCurrentMonth)
                            {
                                var rec = member.PaymentHistory.LastOrDefault(p => p.CycleMonth == CurrentCycleMonth);
                                if (rec != null) member.PaymentHistory.Remove(rec);
                            }
                            else
                            {
                                member.PaymentHistory.Add(new PaymentRecord
                                {
                                    CycleMonth = CurrentCycleMonth,
                                    MonthLabel = CurrentMonthLabel,
                                    AmountEgp = member.MonthlyShareEgp,
                                    PaidAt = DateTime.Now,
                                    Note = "Restored via Undo"
                                });
                            }
                        }
                    }
                    break;

                case AdminActionType.AdvanceCycle:
                    if (last.PreviousCycleMonth.HasValue)
                    {
                        CurrentCycleMonth = last.PreviousCycleMonth.Value;
                    }
                    if (last.PreviousPointerMemberId.HasValue)
                    {
                        RotationList.SetCurrent(m => m.MemberId == last.PreviousPointerMemberId.Value);
                    }
                    EmergencyOverrideMemberId = last.PreviousOverrideMemberId;
                    if (last.AffectedMemberId.HasValue && last.PreviousReceivedPayoutState.HasValue)
                    {
                        var recipient = Directory.FindById(last.AffectedMemberId.Value);
                        if (recipient != null)
                            recipient.HasReceivedPayout = last.PreviousReceivedPayoutState.Value;
                    }
                    foreach (var m in RotationList.GetAllInOrder())
                    {
                        m.DueDate = m.DueDate.AddMonths(-1);
                        m.HasPaidCurrentMonth = m.PaymentHistory.Any(p => p.CycleMonth == CurrentCycleMonth);
                    }
                    break;

                case AdminActionType.GrantEmergencyPayout:
                    EmergencyOverrideMemberId = last.PreviousOverrideMemberId;
                    if (last.RemovedEmergencyRequest != null)
                    {
                        EmergencyQueue.Enqueue(last.RemovedEmergencyRequest);
                    }
                    if (last.AffectedMemberId.HasValue && last.PreviousEmergencyFlag.HasValue)
                    {
                        var m = Directory.FindById(last.AffectedMemberId.Value);
                        if (m != null) m.IsEmergencyPrioritized = last.PreviousEmergencyFlag.Value;
                    }
                    break;

                case AdminActionType.AddEmergencyRequest:
                    if (last.AffectedMemberId.HasValue)
                    {
                        EmergencyQueue.RemoveByMemberId(last.AffectedMemberId.Value);
                        var m = Directory.FindById(last.AffectedMemberId.Value);
                        if (m != null) m.IsEmergencyPrioritized = false;
                    }
                    break;

                case AdminActionType.AddMember:
                case AdminActionType.PromoteFromWaitlist:
                    if (last.AffectedMemberId.HasValue)
                    {
                        int id = last.AffectedMemberId.Value;
                        RotationList.RemoveFirstMatch(m => m.MemberId == id);
                        Directory.Remove(id);
                    }
                    break;
            }

            return $"Undone: {last.Summary}";
        }

        private void SeedSampleData()
        {
            var seedMembers = new[]
            {
                new Member { MemberId = 101, FullName = "Abdelfattah Ibrahim", PhoneNumber = "01010001001", RoleNote = "Teaching Assistant / المعيد", MonthlyShareEgp = 2000m, RotationSlot = 1, HasPaidCurrentMonth = true, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 102, FullName = "Yasmine Elgharib", PhoneNumber = "01010001002", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 2, HasPaidCurrentMonth = true, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 103, FullName = "Gehad Eldewik", PhoneNumber = "01110001003", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 3, HasPaidCurrentMonth = true, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 104, FullName = "Mohamed Ashraf", PhoneNumber = "01210001004", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 4, HasPaidCurrentMonth = false, HasReceivedPayout = false, IsEmergencyPrioritized = true, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 105, FullName = "Mostafa Ayamn", PhoneNumber = "01510001005", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 5, HasPaidCurrentMonth = true, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 106, FullName = "Rola Tarek", PhoneNumber = "01010001006", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 6, HasPaidCurrentMonth = false, HasReceivedPayout = false, IsEmergencyPrioritized = true, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 107, FullName = "Khaled Zahran", PhoneNumber = "01110001007", RoleNote = "Member", MonthlyShareEgp = 2000m, RotationSlot = 7, HasPaidCurrentMonth = true, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) },
                new Member { MemberId = 108, FullName = "Bassel Abdelmaqsoud", PhoneNumber = "01210001008", RoleNote = "Final Turn in Cycle", MonthlyShareEgp = 2000m, RotationSlot = 8, HasPaidCurrentMonth = false, HasReceivedPayout = false, DueDate = new DateTime(2026, 1, 10), JoinedDate = new DateTime(2026, 1, 1) }
            };

            foreach (var m in seedMembers)
            {
                if (m.HasPaidCurrentMonth)
                {
                    m.PaymentHistory.Add(new PaymentRecord
                    {
                        CycleMonth = 1,
                        MonthLabel = "January 2026",
                        AmountEgp = m.MonthlyShareEgp,
                        PaidAt = new DateTime(2026, 1, 5),
                        Note = "Cycle 1 Settled"
                    });
                }

                RotationList.AddLast(m);
                Directory.AddOrUpdate(m);
            }

            RotationList.SetCurrent(m => m.MemberId == 101);

            EmergencyQueue.Enqueue(new EmergencyRequest
            {
                RequestId = 501,
                MemberId = 104,
                MemberName = "Mohamed Ashraf",
                Category = "Medical Emergency",
                Reason = "Urgent surgery deposit required this week",
                UrgencyLevel = 9,
                RequestedAt = DateTime.Now.AddDays(-2)
            });

            EmergencyQueue.Enqueue(new EmergencyRequest
            {
                RequestId = 502,
                MemberId = 106,
                MemberName = "Rola Tarek",
                Category = "Academic Project",
                Reason = "Graduation prototype hardware purchase deadline",
                UrgencyLevel = 6,
                RequestedAt = DateTime.Now.AddDays(-1)
            });

            Waitlist.Enqueue(new Applicant
            {
                ApplicantId = 201,
                FullName = "Salma Nabil",
                PhoneNumber = "01055443322",
                RequestedShareEgp = 2000m,
                AppliedAt = DateTime.Now.AddDays(-4),
                Notes = "Referred by Yasmine Elgharib"
            });

            Waitlist.Enqueue(new Applicant
            {
                ApplicantId = 202,
                FullName = "Omar El-Sayed",
                PhoneNumber = "01144332211",
                RequestedShareEgp = 2000m,
                AppliedAt = DateTime.Now.AddDays(-2),
                Notes = "Ready for next available NMU cycle"
            });
        }
    }
}
