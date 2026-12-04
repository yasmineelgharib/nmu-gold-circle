using System;
using System.Linq;
using System.Windows.Forms;
using SmartGameyaWinForms.Controls;
using SmartGameyaWinForms.Models;
using SmartGameyaWinForms.Services;
using SmartGameyaWinForms.Theme;

namespace SmartGameyaWinForms.Forms
{
    public partial class MainForm : Form
    {
        private readonly GameyaManager _manager = new GameyaManager();

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            SwitchPage(pageDashboard, btnNavDashboard);
            RefreshAllViews();
        }

        private void WireEvents()
        {
            btnNavDashboard.Click += (_, _) => SwitchPage(pageDashboard, btnNavDashboard);
            btnNavMembers.Click += (_, _) => SwitchPage(pageMembers, btnNavMembers);
            btnNavRotation.Click += (_, _) => SwitchPage(pageRotation, btnNavRotation);
            btnNavWaitlist.Click += (_, _) => SwitchPage(pageWaitlist, btnNavWaitlist);
            btnNavUndo.Click += (_, _) => SwitchPage(pageUndo, btnNavUndo);

            btnQuickUndo.Click += (_, _) => ExecuteUndo();
            btnUndoTopAction.Click += (_, _) => ExecuteUndo();

            btnCelebrate.Click += (_, _) =>
            {
                LaunchSparkleCelebration();
                ShowStatus("✨ Sparkle Celebration launched for NMU GOLD CIRCLE!");
            };

            btnAdvanceMonth.Click += (_, _) =>
            {
                string msg = _manager.AdvanceToNextMonth();
                ShowStatus(msg);
                RefreshAllViews();
                LaunchSparkleCelebration();
            };

            btnToggleReminderPaid.Click += (_, _) => ToggleSelectedGridPayment(gridReminders);
            btnMemberTogglePaid.Click += (_, _) => ToggleSelectedGridPayment(gridMembers);

            btnLookupMember.Click += (_, _) => PerformInstantLookup();
            txtLookupQuery.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    PerformInstantLookup();
                }
            };

            btnAddMember.Click += (_, _) =>
            {
                string name = txtNewMemberName.Text.Trim();
                string phone = txtNewMemberPhone.Text.Trim();
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
                {
                    ShowStatus("Please enter both Full Name and Phone Number.");
                    return;
                }

                var (_, msg) = _manager.AddMemberOrWaitlist(name, phone, numNewMemberShare.Value);
                txtNewMemberName.Clear();
                txtNewMemberPhone.Clear();
                ShowStatus(msg);
                RefreshAllViews();
            };

            btnSubmitEmergency.Click += (_, _) =>
            {
                if (cmbEmergencyMember.SelectedItem is not Member selected) return;
                string category = string.IsNullOrWhiteSpace(txtEmergencyCategory.Text) ? "Urgent Expense" : txtEmergencyCategory.Text.Trim();
                string reason = string.IsNullOrWhiteSpace(txtEmergencyReason.Text) ? "Verified member emergency" : txtEmergencyReason.Text.Trim();

                string msg = _manager.SubmitEmergencyRequest(selected.MemberId, category, reason, (int)numUrgency.Value);
                txtEmergencyCategory.Clear();
                txtEmergencyReason.Clear();
                ShowStatus(msg);
                RefreshAllViews();
            };

            btnGrantEmergency.Click += (_, _) =>
            {
                string msg = _manager.GrantHighestPriorityEmergency();
                ShowStatus(msg);
                RefreshAllViews();
                LaunchSparkleCelebration();
            };

            btnJoinWaitlist.Click += (_, _) =>
            {
                string name = txtWaitlistName.Text.Trim();
                string phone = txtWaitlistPhone.Text.Trim();
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
                {
                    ShowStatus("Please enter Applicant Name and Phone Number.");
                    return;
                }

                _manager.Waitlist.Enqueue(new Applicant
                {
                    ApplicantId = new Random().Next(300, 999),
                    FullName = name,
                    PhoneNumber = phone,
                    RequestedShareEgp = numWaitlistShare.Value,
                    AppliedAt = DateTime.Now,
                    Notes = txtWaitlistNotes.Text.Trim()
                });
                txtWaitlistName.Clear();
                txtWaitlistPhone.Clear();
                txtWaitlistNotes.Clear();
                ShowStatus($"Added {name} to the FIFO Waitlist.");
                RefreshAllViews();
            };

            btnPromoteWaitlist.Click += (_, _) =>
            {
                string msg = _manager.PromoteNextFromWaitlist();
                ShowStatus(msg);
                RefreshAllViews();
            };
        }

        private void LaunchSparkleCelebration()
        {
            headerPanel.TriggerSparkleBurst();
            payoutCirclePanel.TriggerSparkleBurst();
            _turnCardSparkles.AddRange(GlitterTheme.CreateBurstParticles(turnCard.Width, turnCard.Height, 24, _celebrationRng));
            turnCard.Invalidate();
            _sparkleTimer.Start();
        }

        private void StepCelebrationParticles()
        {
            headerPanel.StepParticles();
            payoutCirclePanel.StepParticles();

            for (int i = _turnCardSparkles.Count - 1; i >= 0; i--)
            {
                var p = _turnCardSparkles[i];
                p.X += p.Vx;
                p.Y += p.Vy;
                p.Vy += 0.14f;
                p.Alpha -= 8.5f;
                if (p.Alpha <= 0)
                {
                    _turnCardSparkles.RemoveAt(i);
                }
            }
            turnCard.Invalidate();

            if (_turnCardSparkles.Count == 0)
            {
                _sparkleTimer.Stop();
            }
        }

        private void SwitchPage(Panel targetPage, AnimatedPurpleButton activeBtn)
        {
            pageDashboard.Visible = targetPage == pageDashboard;
            pageMembers.Visible = targetPage == pageMembers;
            pageRotation.Visible = targetPage == pageRotation;
            pageWaitlist.Visible = targetPage == pageWaitlist;
            pageUndo.Visible = targetPage == pageUndo;

            var navButtons = new[] { btnNavDashboard, btnNavMembers, btnNavRotation, btnNavWaitlist, btnNavUndo };
            foreach (var btn in navButtons)
            {
                btn.IsActiveNav = btn == activeBtn;
            }
        }

        private void ExecuteUndo()
        {
            string msg = _manager.UndoLastAction();
            ShowStatus(msg);
            RefreshAllViews();
        }

        private void ToggleSelectedGridPayment(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0)
            {
                ShowStatus("Select a member row first to toggle payment status.");
                return;
            }

            if (grid.SelectedRows[0].Cells["MemberId"].Value is int id)
            {
                string msg = _manager.ToggleMemberPayment(id);
                ShowStatus(msg);
                RefreshAllViews();
            }
        }

        private void PerformInstantLookup()
        {
            var found = _manager.Directory.InstantLookup(txtLookupQuery.Text);
            if (found == null)
            {
                lblLookupResult.Text = "No matching member found in O(1) Dictionary.";
                ShowStatus("Lookup returned no match.");
                return;
            }

            string status = found.HasPaidCurrentMonth ? "PAID" : "PENDING";
            lblLookupResult.Text = $"✓ #{found.MemberId} {found.FullName} • {found.PhoneNumber} • {found.MonthlyShareEgp:N0} EGP • {status} • Total Paid: {found.TotalContributed:N0} EGP";
            ShowStatus($"O(1) Dictionary found {found.FullName} instantly.");
        }

        private void ShowStatus(string message)
        {
            statusLabel.Text = $"✨ {DateTime.Now:HH:mm:ss} — {message}";
        }

        private void RefreshAllViews()
        {
            var members = _manager.GetAllMembers();
            var currentRecipient = _manager.CurrentPayoutRecipient;
            var nextMember = _manager.RotationList.NextInRotation;

            lblKpiMonth.Text = $"Month {_manager.CurrentCycleMonth}";
            lblKpiPot.Text = $"{_manager.MonthlyPotTarget:N0} EGP";
            lblKpiCollected.Text = $"{_manager.TotalCollectedThisMonth:N0} EGP";
            lblKpiPending.Text = _manager.PendingPaymentsCount.ToString();
            lblKpiMembers.Text = $"{members.Count} / {_manager.MaxCapacity}";
            lblKpiWaitlist.Text = _manager.Waitlist.Count.ToString();

            payoutCirclePanel.UpdateCircleState(
                members,
                currentRecipient?.MemberId,
                nextMember?.MemberId,
                _manager.CurrentCycleMonth,
                _manager.MonthlyPotTarget,
                _manager.EmergencyOverrideMemberId.HasValue
            );

            if (currentRecipient != null)
            {
                bool hasSpecialRole = !string.IsNullOrWhiteSpace(currentRecipient.RoleNote) && currentRecipient.RoleNote != "Member";
                lblCurrentRecipientBadge.Text = _manager.EmergencyOverrideMemberId.HasValue
                    ? "✨ EMERGENCY PRIORITY TURN ACTIVE"
                    : (hasSpecialRole
                        ? $"Turn {currentRecipient.RotationSlot} — {currentRecipient.RoleNote} ✨"
                        : $"✦ Turn {currentRecipient.RotationSlot} of {members.Count} — Cycle {_manager.CurrentCycleMonth}");

                lblCurrentRecipientTitle.Text = currentRecipient.FullName;
                lblCurrentRecipientMeta.Text =
                    $"Cycle {_manager.CurrentCycleMonth} ({_manager.CurrentMonthLabel})\n" +
                    $"Pot Payout: {_manager.MonthlyPotTarget:N0} EGP • Next: {nextMember?.FullName ?? "-"}";
            }

            gridReminders.DataSource = members.Select(m => new
            {
                m.MemberId,
                Member = m.FullName,
                Due = m.DueDate.ToString("MMM dd"),
                Share = $"{m.MonthlyShareEgp:N0} EGP",
                Status = m.HasPaidCurrentMonth ? "Paid" : "Pending"
            }).ToList();

            gridMembers.DataSource = members.Select(m => new
            {
                m.MemberId,
                Turn = $"Turn {m.RotationSlot}",
                m.FullName,
                Role = m.RoleNote,
                Phone = m.PhoneNumber,
                Share = $"{m.MonthlyShareEgp:N0} EGP",
                CurrentMonth = m.HasPaidCurrentMonth ? "Paid" : "Pending",
                TotalPaid = $"{m.TotalContributed:N0} EGP"
            }).ToList();

            gridRotation.DataSource = members.Select(m => new
            {
                Turn = $"Turn {m.RotationSlot}",
                m.MemberId,
                m.FullName,
                Note = m.RoleNote,
                Pointer = currentRecipient?.MemberId == m.MemberId ? "★ CURRENT" : (nextMember?.MemberId == m.MemberId ? "NEXT →" : ""),
                Payout = m.HasReceivedPayout ? "Completed" : "Waiting"
            }).ToList();

            cmbEmergencyMember.DataSource = members.ToList();
            cmbEmergencyMember.DisplayMember = "FullName";
            gridEmergencies.DataSource = _manager.EmergencyQueue.GetOrderedSnapshot().Select(r => new
            {
                r.RequestId,
                Urgency = $"{r.UrgencyLevel}/10",
                Member = r.MemberName,
                r.Category,
                r.Reason
            }).ToList();

            int pos = 1;
            gridWaitlist.DataSource = _manager.Waitlist.GetAllInOrder().Select(a => new
            {
                QueuePos = $"#{pos++}",
                a.ApplicantId,
                a.FullName,
                a.PhoneNumber,
                Share = $"{a.RequestedShareEgp:N0} EGP",
                a.Notes
            }).ToList();

            gridUndoHistory.DataSource = _manager.ActionHistory.GetAllRecentFirst().Select(log => new
            {
                log.ActionId,
                Time = log.Timestamp.ToString("HH:mm:ss"),
                Action = log.ActionType.ToString(),
                log.Summary
            }).ToList();
        }
    }
}
