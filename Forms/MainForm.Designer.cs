using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartGameyaWinForms.Controls;
using SmartGameyaWinForms.Theme;

namespace SmartGameyaWinForms.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private GlitterHeaderPanel headerPanel = null!;
        private Panel sidebarPanel = null!;
        private Panel contentHostPanel = null!;
        private Panel statusBanner = null!;
        private Label statusLabel = null!;

        private AnimatedPurpleButton btnNavDashboard = null!;
        private AnimatedPurpleButton btnNavMembers = null!;
        private AnimatedPurpleButton btnNavRotation = null!;
        private AnimatedPurpleButton btnNavWaitlist = null!;
        private AnimatedPurpleButton btnNavUndo = null!;
        private AnimatedPurpleButton btnQuickUndo = null!;

        private Panel pageDashboard = null!;
        private Panel pageMembers = null!;
        private Panel pageRotation = null!;
        private Panel pageWaitlist = null!;
        private Panel pageUndo = null!;

        private Label lblKpiMonth = null!;
        private Label lblKpiPot = null!;
        private Label lblKpiCollected = null!;
        private Label lblKpiPending = null!;
        private Label lblKpiMembers = null!;
        private Label lblKpiWaitlist = null!;
        private PayoutCirclePanel payoutCirclePanel = null!;
        private Panel turnCard = null!;
        private Label lblCurrentRecipientBadge = null!;
        private Label lblCurrentRecipientTitle = null!;
        private Label lblCurrentRecipientMeta = null!;
        private AnimatedPurpleButton btnAdvanceMonth = null!;
        private AnimatedPurpleButton btnCelebrate = null!;
        private DataGridView gridReminders = null!;
        private AnimatedPurpleButton btnToggleReminderPaid = null!;

        private TextBox txtLookupQuery = null!;
        private AnimatedPurpleButton btnLookupMember = null!;
        private Label lblLookupResult = null!;
        private TextBox txtNewMemberName = null!;
        private TextBox txtNewMemberPhone = null!;
        private NumericUpDown numNewMemberShare = null!;
        private AnimatedPurpleButton btnAddMember = null!;
        private DataGridView gridMembers = null!;
        private AnimatedPurpleButton btnMemberTogglePaid = null!;

        private DataGridView gridRotation = null!;
        private DataGridView gridEmergencies = null!;
        private ComboBox cmbEmergencyMember = null!;
        private TextBox txtEmergencyCategory = null!;
        private TextBox txtEmergencyReason = null!;
        private NumericUpDown numUrgency = null!;
        private AnimatedPurpleButton btnSubmitEmergency = null!;
        private AnimatedPurpleButton btnGrantEmergency = null!;

        private DataGridView gridWaitlist = null!;
        private TextBox txtWaitlistName = null!;
        private TextBox txtWaitlistPhone = null!;
        private NumericUpDown numWaitlistShare = null!;
        private TextBox txtWaitlistNotes = null!;
        private AnimatedPurpleButton btnJoinWaitlist = null!;
        private AnimatedPurpleButton btnPromoteWaitlist = null!;

        private DataGridView gridUndoHistory = null!;
        private AnimatedPurpleButton btnUndoTopAction = null!;

        private readonly List<SparkleParticle> _turnCardSparkles = new List<SparkleParticle>();
        private readonly Random _celebrationRng = new Random();
        private System.Windows.Forms.Timer _sparkleTimer = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _sparkleTimer?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "NMU GOLD CIRCLE — Smart Gam'eya Management System";
            Size = new Size(1420, 900);
            MinimumSize = new Size(1240, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = GlitterTheme.LavenderBackground;
            Font = new Font("Segoe UI", 11f, FontStyle.Regular);
            DoubleBuffered = true;

            _sparkleTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _sparkleTimer.Tick += (_, _) => StepCelebrationParticles();

            headerPanel = new GlitterHeaderPanel();
            Controls.Add(headerPanel);

            statusBanner = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = GlitterTheme.WarmStarlight,
                Padding = new Padding(22, 8, 22, 8)
            };
            statusBanner.Paint += (_, e) =>
            {
                using var pen = new Pen(GlitterTheme.ChampagneGold, 1.2f);
                e.Graphics.DrawLine(pen, 0, 0, statusBanner.Width, 0);
            };
            statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "✨ Welcome to NMU GOLD CIRCLE — All 5 core data structures initialized.",
                ForeColor = GlitterTheme.DeepViolet,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
            statusBanner.Controls.Add(statusLabel);
            Controls.Add(statusBanner);

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = GlitterTheme.PearlCard,
                Padding = new Padding(16, 20, 16, 20)
            };
            sidebarPanel.Paint += (_, e) =>
            {
                using var pen = new Pen(GlitterTheme.LavenderBorder, 1.5f);
                e.Graphics.DrawLine(pen, sidebarPanel.Width - 1, 0, sidebarPanel.Width - 1, sidebarPanel.Height);
            };
            Controls.Add(sidebarPanel);

            btnNavDashboard = CreateNavButton("✨  Dashboard & Circle", 20);
            btnNavMembers = CreateNavButton("♥  Members & Lookup", 76);
            btnNavRotation = CreateNavButton("✧  Rotation & Emergencies", 132);
            btnNavWaitlist = CreateNavButton("✿  FIFO Waitlist", 188);
            btnNavUndo = CreateNavButton("↺  Undo Stack", 244);

            btnQuickUndo = new AnimatedPurpleButton
            {
                Text = "↺ Undo Last Action",
                Location = new Point(16, 322),
                Width = 226,
                Height = 48,
                Variant = PurpleButtonVariant.GoldAccent
            };

            sidebarPanel.Controls.AddRange(new Control[]
            {
                btnNavDashboard, btnNavMembers, btnNavRotation, btnNavWaitlist, btnNavUndo, btnQuickUndo
            });

            contentHostPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = GlitterTheme.LavenderBackground,
                Padding = new Padding(22)
            };
            Controls.Add(contentHostPanel);
            contentHostPanel.BringToFront();

            BuildDashboardPage();
            BuildMembersPage();
            BuildRotationPage();
            BuildWaitlistPage();
            BuildUndoPage();
        }

        private AnimatedPurpleButton CreateNavButton(string text, int top)
        {
            return new AnimatedPurpleButton
            {
                Text = text,
                Location = new Point(16, top),
                Width = 226,
                Height = 46,
                Variant = PurpleButtonVariant.Navigation,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Regular)
            };
        }

        private Label CreateKpiCard(Panel parent, string title, int x, int y, int w)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 88),
                BackColor = GlitterTheme.PearlCard,
                Padding = new Padding(14)
            };
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, card.Width - 3, card.Height - 3);
                using var path = GlitterTheme.CreateRoundedRect(rect, 14);
                using var brush = new SolidBrush(GlitterTheme.PearlCard);
                using var pen = new Pen(GlitterTheme.LavenderBorder, 1.4f);
                g.FillPath(brush, path);
                GlitterTheme.DrawGlossSheen(g, rect, 14, 70);
                g.DrawPath(pen, path);
                GlitterTheme.DrawFourPointSparkle(g, card.Width - 18, 16, 5f, GlitterTheme.ChampagneGold);
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(14, 12),
                AutoSize = true,
                ForeColor = GlitterTheme.MutedLavenderInk,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Regular)
            };
            var lblVal = new Label
            {
                Text = "-",
                Location = new Point(14, 40),
                AutoSize = true,
                ForeColor = GlitterTheme.DeepViolet,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblVal);
            parent.Controls.Add(card);
            return lblVal;
        }

        private void BuildDashboardPage()
        {
            pageDashboard = new Panel { Dock = DockStyle.Fill, BackColor = GlitterTheme.LavenderBackground };

            lblKpiMonth = CreateKpiCard(pageDashboard, "Current Month", 0, 0, 174);
            lblKpiPot = CreateKpiCard(pageDashboard, "Pot Value", 186, 0, 184);
            lblKpiCollected = CreateKpiCard(pageDashboard, "Total Collected", 382, 0, 184);
            lblKpiPending = CreateKpiCard(pageDashboard, "Pending Payments", 578, 0, 174);
            lblKpiMembers = CreateKpiCard(pageDashboard, "Active Members", 764, 0, 166);
            lblKpiWaitlist = CreateKpiCard(pageDashboard, "Waitlist Count", 942, 0, 166);

            payoutCirclePanel = new PayoutCirclePanel
            {
                Location = new Point(0, 104),
                Size = new Size(540, 560)
            };
            pageDashboard.Controls.Add(payoutCirclePanel);

            turnCard = new Panel
            {
                Location = new Point(560, 104),
                Size = new Size(548, 164),
                BackColor = GlitterTheme.WarmStarlight,
                Padding = new Padding(18)
            };
            turnCard.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, turnCard.Width - 3, turnCard.Height - 3);
                using var path = GlitterTheme.CreateRoundedRect(rect, 16);
                using var bgBrush = new LinearGradientBrush(rect, GlitterTheme.WarmStarlight, GlitterTheme.LilacSurface, LinearGradientMode.ForwardDiagonal);
                using var pen = new Pen(GlitterTheme.ChampagneGold, 2f);
                g.FillPath(bgBrush, path);
                GlitterTheme.DrawGlossSheen(g, rect, 16, 95);
                g.DrawPath(pen, path);

                GlitterTheme.DrawFourPointSparkle(g, turnCard.Width - 28, 26, 8f, GlitterTheme.ChampagneGold);
                GlitterTheme.DrawFourPointSparkle(g, turnCard.Width - 52, 46, 5f, GlitterTheme.ElectricPurple);

                foreach (var p in _turnCardSparkles)
                {
                    Color c = Color.FromArgb((int)Math.Clamp(p.Alpha, 0, 255), p.Color);
                    GlitterTheme.DrawFourPointSparkle(g, p.X, p.Y, p.Size, c);
                }
            };

            lblCurrentRecipientBadge = new Label
            {
                Location = new Point(18, 14),
                Size = new Size(490, 24),
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Regular),
                ForeColor = GlitterTheme.RoyalViolet,
                BackColor = Color.Transparent
            };
            lblCurrentRecipientTitle = new Label
            {
                Location = new Point(18, 40),
                Size = new Size(340, 32),
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet,
                BackColor = Color.Transparent
            };
            lblCurrentRecipientMeta = new Label
            {
                Location = new Point(18, 76),
                Size = new Size(330, 68),
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = GlitterTheme.PlumIndigoInk,
                BackColor = Color.Transparent
            };

            btnAdvanceMonth = new AnimatedPurpleButton
            {
                Text = "Advance Cycle →",
                Location = new Point(358, 44),
                Width = 172,
                Height = 46,
                Variant = PurpleButtonVariant.Primary
            };
            btnCelebrate = new AnimatedPurpleButton
            {
                Text = "Sparkle Celebration ✨",
                Location = new Point(358, 100),
                Width = 172,
                Height = 46,
                Variant = PurpleButtonVariant.GoldAccent
            };

            turnCard.Controls.AddRange(new Control[]
            {
                lblCurrentRecipientBadge, lblCurrentRecipientTitle, lblCurrentRecipientMeta, btnAdvanceMonth, btnCelebrate
            });
            pageDashboard.Controls.Add(turnCard);

            var remindersHeader = new Label
            {
                Text = "✦ Payment Reminders & Due Status",
                Location = new Point(560, 286),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };
            btnToggleReminderPaid = new AnimatedPurpleButton
            {
                Text = "Toggle Paid Status",
                Location = new Point(918, 280),
                Width = 190,
                Height = 44,
                Variant = PurpleButtonVariant.SoftLavender
            };

            gridReminders = new DataGridView
            {
                Location = new Point(560, 334),
                Size = new Size(548, 330)
            };
            GlitterTheme.StyleDataGridView(gridReminders);

            pageDashboard.Controls.AddRange(new Control[] { remindersHeader, btnToggleReminderPaid, gridReminders });
            contentHostPanel.Controls.Add(pageDashboard);
        }

        private void BuildMembersPage()
        {
            pageMembers = new Panel { Dock = DockStyle.Fill, BackColor = GlitterTheme.LavenderBackground, Visible = false };

            var lookupTitle = new Label
            {
                Text = "✦ Instant O(1) Member Lookup (Dictionary<int, Member> & Dictionary<string, Member>)",
                Location = new Point(0, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };

            txtLookupQuery = new TextBox
            {
                Location = new Point(0, 38),
                Width = 340,
                Font = new Font("Segoe UI", 11.5f),
                PlaceholderText = "Enter Member ID (101) or Phone (010...)"
            };
            btnLookupMember = new AnimatedPurpleButton
            {
                Text = "Lookup O(1)",
                Location = new Point(354, 34),
                Width = 140,
                Height = 44,
                Variant = PurpleButtonVariant.Primary
            };

            lblLookupResult = new Label
            {
                Location = new Point(508, 34),
                Size = new Size(600, 44),
                BackColor = GlitterTheme.PearlCard,
                ForeColor = GlitterTheme.PlumIndigoInk,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Regular),
                Padding = new Padding(12, 10, 12, 0),
                Text = "Enter a Member ID or Phone Number for instant O(1) profile lookup."
            };

            txtNewMemberName = new TextBox { Location = new Point(0, 96), Width = 240, Font = new Font("Segoe UI", 11.5f), PlaceholderText = "Full Name" };
            txtNewMemberPhone = new TextBox { Location = new Point(254, 96), Width = 180, Font = new Font("Segoe UI", 11.5f), PlaceholderText = "Phone (010...)" };
            numNewMemberShare = new NumericUpDown
            {
                Location = new Point(448, 96),
                Width = 130,
                Font = new Font("Segoe UI", 11.5f),
                Minimum = 500,
                Maximum = 50000,
                Increment = 500,
                Value = 2000
            };
            btnAddMember = new AnimatedPurpleButton
            {
                Text = "+ Add Member / Waitlist",
                Location = new Point(592, 90),
                Width = 225,
                Height = 46,
                Variant = PurpleButtonVariant.Primary
            };

            btnMemberTogglePaid = new AnimatedPurpleButton
            {
                Text = "Mark / Unmark Paid",
                Location = new Point(898, 90),
                Width = 210,
                Height = 46,
                Variant = PurpleButtonVariant.SoftLavender
            };

            gridMembers = new DataGridView { Location = new Point(0, 152), Size = new Size(1108, 512) };
            GlitterTheme.StyleDataGridView(gridMembers);

            pageMembers.Controls.AddRange(new Control[]
            {
                lookupTitle, txtLookupQuery, btnLookupMember, lblLookupResult,
                txtNewMemberName, txtNewMemberPhone, numNewMemberShare, btnAddMember, btnMemberTogglePaid,
                gridMembers
            });
            contentHostPanel.Controls.Add(pageMembers);
        }

        private void BuildRotationPage()
        {
            pageRotation = new Panel { Dock = DockStyle.Fill, BackColor = GlitterTheme.LavenderBackground, Visible = false };

            var lblRot = new Label
            {
                Text = "✦ Circular Linked List Rotation Order",
                Location = new Point(0, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };
            gridRotation = new DataGridView { Location = new Point(0, 40), Size = new Size(525, 624) };
            GlitterTheme.StyleDataGridView(gridRotation);

            var lblEm = new Label
            {
                Text = "✧ Emergency Priority Queue (Urgency 1–10)",
                Location = new Point(548, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };
            btnGrantEmergency = new AnimatedPurpleButton
            {
                Text = "★ Grant Top Emergency Payout",
                Location = new Point(848, 36),
                Width = 260,
                Height = 46,
                Variant = PurpleButtonVariant.GoldAccent
            };

            cmbEmergencyMember = new ComboBox
            {
                Location = new Point(548, 40),
                Width = 205,
                Font = new Font("Segoe UI", 11f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            numUrgency = new NumericUpDown
            {
                Location = new Point(764, 40),
                Width = 74,
                Font = new Font("Segoe UI", 11f),
                Minimum = 1,
                Maximum = 10,
                Value = 8
            };
            txtEmergencyCategory = new TextBox
            {
                Location = new Point(548, 92),
                Width = 205,
                Font = new Font("Segoe UI", 11f),
                PlaceholderText = "Category (Medical)"
            };
            txtEmergencyReason = new TextBox
            {
                Location = new Point(764, 92),
                Width = 215,
                Font = new Font("Segoe UI", 11f),
                PlaceholderText = "Emergency reason"
            };
            btnSubmitEmergency = new AnimatedPurpleButton
            {
                Text = "Queue",
                Location = new Point(990, 88),
                Width = 118,
                Height = 44,
                Variant = PurpleButtonVariant.Primary
            };

            gridEmergencies = new DataGridView { Location = new Point(548, 146), Size = new Size(560, 518) };
            GlitterTheme.StyleDataGridView(gridEmergencies);

            pageRotation.Controls.AddRange(new Control[]
            {
                lblRot, gridRotation, lblEm, btnGrantEmergency,
                cmbEmergencyMember, numUrgency, txtEmergencyCategory, txtEmergencyReason, btnSubmitEmergency,
                gridEmergencies
            });
            contentHostPanel.Controls.Add(pageRotation);
        }

        private void BuildWaitlistPage()
        {
            pageWaitlist = new Panel { Dock = DockStyle.Fill, BackColor = GlitterTheme.LavenderBackground, Visible = false };

            var lblTitle = new Label
            {
                Text = "✿ FIFO Waitlist Queue (Queue<Applicant>)",
                Location = new Point(0, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };

            txtWaitlistName = new TextBox { Location = new Point(0, 44), Width = 220, Font = new Font("Segoe UI", 11f), PlaceholderText = "Applicant Name" };
            txtWaitlistPhone = new TextBox { Location = new Point(232, 44), Width = 160, Font = new Font("Segoe UI", 11f), PlaceholderText = "Phone" };
            numWaitlistShare = new NumericUpDown { Location = new Point(404, 44), Width = 115, Font = new Font("Segoe UI", 11f), Minimum = 500, Maximum = 50000, Increment = 500, Value = 2000 };
            txtWaitlistNotes = new TextBox { Location = new Point(530, 44), Width = 195, Font = new Font("Segoe UI", 11f), PlaceholderText = "Notes / Referral" };
            btnJoinWaitlist = new AnimatedPurpleButton
            {
                Text = "Enqueue",
                Location = new Point(738, 38),
                Width = 150,
                Height = 46,
                Variant = PurpleButtonVariant.SoftLavender
            };

            btnPromoteWaitlist = new AnimatedPurpleButton
            {
                Text = "Promote Next (FIFO) →",
                Location = new Point(898, 38),
                Width = 210,
                Height = 46,
                Variant = PurpleButtonVariant.Primary
            };

            gridWaitlist = new DataGridView { Location = new Point(0, 98), Size = new Size(1108, 566) };
            GlitterTheme.StyleDataGridView(gridWaitlist);

            pageWaitlist.Controls.AddRange(new Control[]
            {
                lblTitle, txtWaitlistName, txtWaitlistPhone, numWaitlistShare, txtWaitlistNotes,
                btnJoinWaitlist, btnPromoteWaitlist, gridWaitlist
            });
            contentHostPanel.Controls.Add(pageWaitlist);
        }

        private void BuildUndoPage()
        {
            pageUndo = new Panel { Dock = DockStyle.Fill, BackColor = GlitterTheme.LavenderBackground, Visible = false };

            var lblTitle = new Label
            {
                Text = "↺ Admin Undo History (LIFO Stack<ActionLog>)",
                Location = new Point(0, 4),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = GlitterTheme.DeepViolet
            };
            btnUndoTopAction = new AnimatedPurpleButton
            {
                Text = "↺ Pop & Undo Latest Action",
                Location = new Point(848, 0),
                Width = 260,
                Height = 46,
                Variant = PurpleButtonVariant.GoldAccent
            };

            gridUndoHistory = new DataGridView { Location = new Point(0, 58), Size = new Size(1108, 606) };
            GlitterTheme.StyleDataGridView(gridUndoHistory);

            pageUndo.Controls.AddRange(new Control[] { lblTitle, btnUndoTopAction, gridUndoHistory });
            contentHostPanel.Controls.Add(pageUndo);
        }
    }
}
