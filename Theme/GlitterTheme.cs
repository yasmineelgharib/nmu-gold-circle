using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartGameyaWinForms.Theme
{
    public class SparkleParticle
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Vx { get; set; }
        public float Vy { get; set; }
        public float Size { get; set; }
        public float Alpha { get; set; }
        public Color Color { get; set; }
    }

    public static class GlitterTheme
    {
        public static readonly Color LavenderBackground = ColorTranslator.FromHtml("#F5F0FF");
        public static readonly Color LilacSurface = ColorTranslator.FromHtml("#EDE4FF");
        public static readonly Color PearlCard = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color LavenderBorder = ColorTranslator.FromHtml("#DDD6FE");

        public static readonly Color ElectricPurple = ColorTranslator.FromHtml("#8B5CF6");
        public static readonly Color RoyalViolet = ColorTranslator.FromHtml("#7C3AED");
        public static readonly Color OrchidPurple = ColorTranslator.FromHtml("#A855F7");
        public static readonly Color DeepViolet = ColorTranslator.FromHtml("#6D28D9");

        public static readonly Color ChampagneGold = ColorTranslator.FromHtml("#FFD700");
        public static readonly Color SoftGoldGlow = ColorTranslator.FromHtml("#FDE68A");
        public static readonly Color WarmStarlight = ColorTranslator.FromHtml("#FFFBEB");

        public static readonly Color PlumIndigoInk = ColorTranslator.FromHtml("#2E1065");
        public static readonly Color MutedLavenderInk = ColorTranslator.FromHtml("#5B21B6");

        public static readonly Color PaidEmerald = ColorTranslator.FromHtml("#15803D");
        public static readonly Color PaidTint = ColorTranslator.FromHtml("#ECFDF5");
        public static readonly Color PendingAmber = ColorTranslator.FromHtml("#B45309");
        public static readonly Color PendingTint = ColorTranslator.FromHtml("#FFFBEB");

        public static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();

            if (diameter <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawFourPointSparkle(Graphics g, float cx, float cy, float size, Color color)
        {
            using var brush = new SolidBrush(color);
            var points = new PointF[]
            {
                new PointF(cx, cy - size),
                new PointF(cx + size * 0.28f, cy - size * 0.28f),
                new PointF(cx + size, cy),
                new PointF(cx + size * 0.28f, cy + size * 0.28f),
                new PointF(cx, cy + size),
                new PointF(cx - size * 0.28f, cy + size * 0.28f),
                new PointF(cx - size, cy),
                new PointF(cx - size * 0.28f, cy - size * 0.28f)
            };
            g.FillPolygon(brush, points);
        }

        public static void DrawGlossSheen(Graphics g, Rectangle bounds, int radius, int topAlpha = 95)
        {
            var sheenRect = new Rectangle(bounds.X + 1, bounds.Y + 1, Math.Max(1, bounds.Width - 2), Math.Max(1, bounds.Height / 2));
            using var sheenPath = CreateRoundedRect(sheenRect, Math.Max(4, radius - 2));
            using var sheenBrush = new LinearGradientBrush(
                sheenRect,
                Color.FromArgb(topAlpha, Color.White),
                Color.FromArgb(0, Color.White),
                LinearGradientMode.Vertical);
            g.FillPath(sheenBrush, sheenPath);
        }

        public static List<SparkleParticle> CreateBurstParticles(int width, int height, int count, Random rng)
        {
            Color[] palette =
            {
                ChampagneGold,
                SoftGoldGlow,
                ElectricPurple,
                OrchidPurple,
                RoyalViolet,
                Color.White
            };

            var list = new List<SparkleParticle>(count);
            for (int i = 0; i < count; i++)
            {
                double angle = rng.NextDouble() * Math.PI * 2;
                float speed = 2.0f + (float)rng.NextDouble() * 6.5f;
                list.Add(new SparkleParticle
                {
                    X = width * (0.2f + (float)rng.NextDouble() * 0.6f),
                    Y = height * (0.25f + (float)rng.NextDouble() * 0.45f),
                    Vx = (float)(Math.Cos(angle) * speed),
                    Vy = (float)(Math.Sin(angle) * speed) - 1.5f,
                    Size = 5f + (float)rng.NextDouble() * 7f,
                    Alpha = 255f,
                    Color = palette[rng.Next(palette.Length)]
                });
            }
            return list;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = PearlCard;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = LilacSurface;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 42;
            grid.Font = new Font("Segoe UI", 11f, FontStyle.Regular);

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersDefaultCellStyle.BackColor = LilacSurface;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = DeepViolet;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Regular);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.DefaultCellStyle.BackColor = PearlCard;
            grid.DefaultCellStyle.ForeColor = PlumIndigoInk;
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DDD6FE");
            grid.DefaultCellStyle.SelectionForeColor = PlumIndigoInk;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FAF7FF");
        }
    }
}
