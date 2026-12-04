using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartGameyaWinForms.Theme;

namespace SmartGameyaWinForms.Controls
{
    public class GlitterHeaderPanel : Panel
    {
        private readonly List<SparkleParticle> _burstParticles = new List<SparkleParticle>();
        private readonly Random _rng = new Random();

        public string BannerTitle { get; set; } = "✨ NMU GOLD CIRCLE ✨";
        public string BannerSubtitle { get; set; } = "Smart Gam'eya Management System • Royal Violet & Champagne Gold Ledger";

        public GlitterHeaderPanel()
        {
            DoubleBuffered = true;
            Height = 96;
            Dock = DockStyle.Top;
            Padding = new Padding(26, 14, 26, 14);
        }

        public void TriggerSparkleBurst()
        {
            _burstParticles.AddRange(GlitterTheme.CreateBurstParticles(Width, Height, 22, _rng));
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
                p.Vy += 0.14f;
                p.Alpha -= 9f;
                if (p.Alpha <= 0)
                {
                    _burstParticles.RemoveAt(i);
                }
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width, Height);
            using var brush = new LinearGradientBrush(
                rect,
                ColorTranslator.FromHtml("#EDE4FF"),
                ColorTranslator.FromHtml("#FFFBEB"),
                LinearGradientMode.Horizontal);
            g.FillRectangle(brush, rect);

            GlitterTheme.DrawGlossSheen(g, rect, 0, 85);

            GlitterTheme.DrawFourPointSparkle(g, 28, 32, 9, GlitterTheme.ChampagneGold);
            GlitterTheme.DrawFourPointSparkle(g, Width - 46, 26, 10, GlitterTheme.ChampagneGold);
            GlitterTheme.DrawFourPointSparkle(g, Width - 84, 54, 7, GlitterTheme.ElectricPurple);
            GlitterTheme.DrawFourPointSparkle(g, Width - 122, 24, 5, GlitterTheme.OrchidPurple);

            using var dotBrush = new SolidBrush(Color.FromArgb(110, GlitterTheme.ElectricPurple));
            g.FillEllipse(dotBrush, Width - 155, 60, 6, 6);
            g.FillEllipse(dotBrush, Width - 62, 66, 5, 5);

            foreach (var p in _burstParticles)
            {
                Color c = Color.FromArgb((int)Math.Clamp(p.Alpha, 0, 255), p.Color);
                GlitterTheme.DrawFourPointSparkle(g, p.X, p.Y, p.Size, c);
            }

            using var borderPen = new Pen(GlitterTheme.LavenderBorder, 1.8f);
            g.DrawLine(borderPen, 0, Height - 1, Width, Height - 1);

            using var titleFont = new Font("Segoe UI", 21f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI Semibold", 11f, FontStyle.Regular);
            using var titleBrush = new SolidBrush(GlitterTheme.DeepViolet);
            using var subBrush = new SolidBrush(GlitterTheme.MutedLavenderInk);

            g.DrawString(BannerTitle, titleFont, titleBrush, 46, 12);
            g.DrawString(BannerSubtitle, subFont, subBrush, 50, 56);
        }
    }
}
