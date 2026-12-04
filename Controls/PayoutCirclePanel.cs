using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartGameyaWinForms.Models;
using SmartGameyaWinForms.Theme;

namespace SmartGameyaWinForms.Controls
{
    public class PayoutCirclePanel : Panel
    {
        private List<Member> _members = new List<Member>();
        private int? _currentRecipientId;
        private int? _nextInLineId;
        private int _cycleMonth = 1;
        private decimal _potValue;
        private bool _isEmergencyOverride;
        private readonly List<SparkleParticle> _burstParticles = new List<SparkleParticle>();
        private readonly Random _rng = new Random();

        public PayoutCirclePanel()
        {
            DoubleBuffered = true;
            BackColor = GlitterTheme.PearlCard;
            ResizeRedraw = true;
        }

        public void TriggerSparkleBurst()
        {
            _burstParticles.AddRange(GlitterTheme.CreateBurstParticles(Width, Height, 34, _rng));
            Invalidate();
        }

        public void StepParticles()
        {
            if (_burstParticles.Count == 0) return;

            for (int i = _burstParticles.Count - 1; i >= 0; i--)
            {
                var p = _burstParticles[i];
                p.X += p.Vx;
                p.Y += p.Vy;
                p.Vy += 0.16f;
                p.Alpha -= 8f;
                if (p.Alpha <= 0)
                {
                    _burstParticles.RemoveAt(i);
                }
            }
            Invalidate();
        }

        public void UpdateCircleState(
            List<Member> members,
            int? currentRecipientId,
            int? nextInLineId,
            int cycleMonth,
            decimal potValue,
            bool isEmergencyOverride)
        {
            _members = members ?? new List<Member>();
            _currentRecipientId = currentRecipientId;
            _nextInLineId = nextInLineId;
            _cycleMonth = cycleMonth;
            _potValue = potValue;
            _isEmergencyOverride = isEmergencyOverride;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var cardBounds = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var cardPath = GlitterTheme.CreateRoundedRect(cardBounds, 18))
            using (var cardBrush = new SolidBrush(GlitterTheme.PearlCard))
            using (var cardPen = new Pen(GlitterTheme.LavenderBorder, 1.5f))
            {
                g.FillPath(cardBrush, cardPath);
                GlitterTheme.DrawGlossSheen(g, cardBounds, 18, 60);
                g.DrawPath(cardPen, cardPath);
            }

            using var headerFont = new Font("Segoe UI", 13f, FontStyle.Bold);
            using var headerBrush = new SolidBrush(GlitterTheme.DeepViolet);
            g.DrawString("✦ NMU GOLD CIRCLE — Live Payout Orbit", headerFont, headerBrush, 20, 16);

            if (_members.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 11f);
                using var emptyBrush = new SolidBrush(GlitterTheme.MutedLavenderInk);
                g.DrawString("No active members in rotation.", emptyFont, emptyBrush, 24, 58);
                return;
            }

            float cx = Width / 2f;
            float cy = (Height + 28) / 2f;
            float orbitRadius = Math.Min(Width, Height - 52) * 0.34f;
            if (orbitRadius < 80f) orbitRadius = 80f;

            using (var ringPen = new Pen(GlitterTheme.LavenderBorder, 2.2f) { DashStyle = DashStyle.Dash })
            {
                g.DrawEllipse(ringPen, cx - orbitRadius, cy - orbitRadius, orbitRadius * 2, orbitRadius * 2);
            }

            GlitterTheme.DrawFourPointSparkle(g, cx - orbitRadius - 28, cy - orbitRadius * 0.62f, 7, GlitterTheme.ChampagneGold);
            GlitterTheme.DrawFourPointSparkle(g, cx + orbitRadius + 26, cy + orbitRadius * 0.55f, 8, GlitterTheme.OrchidPurple);
            GlitterTheme.DrawFourPointSparkle(g, cx + orbitRadius + 16, cy - orbitRadius * 0.72f, 5, GlitterTheme.ElectricPurple);

            float hubRadius = orbitRadius * 0.43f;
            var hubRect = new RectangleF(cx - hubRadius, cy - hubRadius, hubRadius * 2, hubRadius * 2);
            using (var hubBrush = new LinearGradientBrush(
                hubRect,
                GlitterTheme.WarmStarlight,
                GlitterTheme.LilacSurface,
                LinearGradientMode.ForwardDiagonal))
            using (var hubPen = new Pen(GlitterTheme.ChampagneGold, 2.6f))
            {
                g.FillEllipse(hubBrush, hubRect);
                g.DrawEllipse(hubPen, hubRect);
            }

            using var monthFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var potFont = new Font("Segoe UI", 14.5f, FontStyle.Bold);
            using var tagFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular);
            var centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.DrawString($"MONTH {_cycleMonth}", monthFont, new SolidBrush(GlitterTheme.DeepViolet), new PointF(cx, cy - 22), centerFormat);
            g.DrawString($"{_potValue:N0} EGP", potFont, new SolidBrush(GlitterTheme.PlumIndigoInk), new PointF(cx, cy + 2), centerFormat);
            g.DrawString(_isEmergencyOverride ? "✨ Emergency Turn" : "Total Pot Value", tagFont, new SolidBrush(GlitterTheme.MutedLavenderInk), new PointF(cx, cy + 26), centerFormat);

            int count = _members.Count;
            float nodeRadius = Math.Max(28f, Math.Min(38f, orbitRadius * 0.25f));

            for (int i = 0; i < count; i++)
            {
                var member = _members[i];
                double angle = -Math.PI / 2.0 + (2.0 * Math.PI * i / count);
                float nx = cx + (float)(orbitRadius * Math.Cos(angle));
                float ny = cy + (float)(orbitRadius * Math.Sin(angle));

                bool isCurrent = _currentRecipientId.HasValue && member.MemberId == _currentRecipientId.Value;
                bool isNext = _nextInLineId.HasValue && member.MemberId == _nextInLineId.Value;

                var nodeRect = new RectangleF(nx - nodeRadius, ny - nodeRadius, nodeRadius * 2, nodeRadius * 2);

                if (isCurrent)
                {
                    var haloRect = new RectangleF(nx - nodeRadius - 7, ny - nodeRadius - 7, (nodeRadius + 7) * 2, (nodeRadius + 7) * 2);
                    using var haloBrush = new SolidBrush(Color.FromArgb(140, GlitterTheme.SoftGoldGlow));
                    using var haloPen = new Pen(GlitterTheme.ChampagneGold, 2.8f);
                    g.FillEllipse(haloBrush, haloRect);
                    g.DrawEllipse(haloPen, haloRect);
                    GlitterTheme.DrawFourPointSparkle(g, nx + nodeRadius + 2, ny - nodeRadius, 8, GlitterTheme.ChampagneGold);
                }

                Color fill = isCurrent
                    ? GlitterTheme.WarmStarlight
                    : (member.HasPaidCurrentMonth ? GlitterTheme.PearlCard : GlitterTheme.PendingTint);

                Color border = isCurrent
                    ? GlitterTheme.RoyalViolet
                    : (member.HasPaidCurrentMonth ? GlitterTheme.PaidEmerald : GlitterTheme.PendingAmber);

                using (var nodeBrush = new SolidBrush(fill))
                using (var nodePen = new Pen(border, isCurrent ? 2.8f : 2.0f))
                {
                    g.FillEllipse(nodeBrush, nodeRect);
                    g.DrawEllipse(nodePen, nodeRect);
                }

                string firstName = member.FullName.Split(' ')[0];
                using var slotFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                using var nameFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                using var stateFont = new Font("Segoe UI", 8f, FontStyle.Bold);

                g.DrawString($"Turn {member.RotationSlot}", slotFont, new SolidBrush(GlitterTheme.MutedLavenderInk), new PointF(nx, ny - 14), centerFormat);
                g.DrawString(firstName, nameFont, new SolidBrush(GlitterTheme.PlumIndigoInk), new PointF(nx, ny + 2), centerFormat);

                string badge = isCurrent ? "★ PAYOUT" : (isNext ? "NEXT" : (member.HasPaidCurrentMonth ? "PAID" : "DUE"));
                Color badgeColor = isCurrent ? GlitterTheme.DeepViolet : (member.HasPaidCurrentMonth ? GlitterTheme.PaidEmerald : GlitterTheme.PendingAmber);
                g.DrawString(badge, stateFont, new SolidBrush(badgeColor), new PointF(nx, ny + 17), centerFormat);

                if (member.IsEmergencyPrioritized)
                {
                    GlitterTheme.DrawFourPointSparkle(g, nx - nodeRadius + 2, ny - nodeRadius + 2, 6, GlitterTheme.OrchidPurple);
                }
            }

            foreach (var p in _burstParticles)
            {
                Color c = Color.FromArgb((int)Math.Clamp(p.Alpha, 0, 255), p.Color);
                GlitterTheme.DrawFourPointSparkle(g, p.X, p.Y, p.Size, c);
            }
        }
    }
}
