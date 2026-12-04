using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartGameyaWinForms.Theme;

namespace SmartGameyaWinForms.Controls
{
    public enum PurpleButtonVariant
    {
        Primary,
        GoldAccent,
        SoftLavender,
        Navigation
    }

    public class AnimatedPurpleButton : Button
    {
        private bool _isHovered;
        private bool _isPressed;
        private bool _isActiveNav;
        private int _flashTicks;
        private readonly System.Windows.Forms.Timer _bounceTimer;

        public PurpleButtonVariant Variant { get; set; } = PurpleButtonVariant.Primary;
        public int CornerRadius { get; set; } = 12;

        public bool IsActiveNav
        {
            get => _isActiveNav;
            set
            {
                _isActiveNav = value;
                Invalidate();
            }
        }

        public AnimatedPurpleButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Height = 46;
            Font = new Font("Segoe UI Semibold", 11f, FontStyle.Regular);

            _bounceTimer = new System.Windows.Forms.Timer { Interval = 25 };
            _bounceTimer.Tick += (_, _) =>
            {
                if (_flashTicks > 0)
                {
                    _flashTicks--;
                    Invalidate();
                }
                else
                {
                    _bounceTimer.Stop();
                }
            };
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                _flashTicks = 8;
                _bounceTimer.Start();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? GlitterTheme.LavenderBackground);

            int yOffset = _isPressed ? 2 : (_isHovered ? -1 : 0);
            var bounds = new Rectangle(2, 2 + yOffset, Width - 5, Height - 6);
            if (bounds.Width < 10 || bounds.Height < 10) return;

            Color topColor;
            Color bottomColor;
            Color borderColor;
            Color textColor;

            switch (Variant)
            {
                case PurpleButtonVariant.GoldAccent:
                    topColor = _isPressed ? GlitterTheme.SoftGoldGlow : (_isHovered ? ColorTranslator.FromHtml("#FEF3C7") : GlitterTheme.WarmStarlight);
                    bottomColor = _isHovered ? GlitterTheme.SoftGoldGlow : ColorTranslator.FromHtml("#FEF3C7");
                    borderColor = _flashTicks > 0 ? GlitterTheme.RoyalViolet : GlitterTheme.ChampagneGold;
                    textColor = GlitterTheme.DeepViolet;
                    break;

                case PurpleButtonVariant.SoftLavender:
                    topColor = _isPressed ? GlitterTheme.LilacSurface : (_isHovered ? GlitterTheme.LilacSurface : GlitterTheme.PearlCard);
                    bottomColor = _isHovered ? ColorTranslator.FromHtml("#E4D8FF") : GlitterTheme.LavenderBackground;
                    borderColor = _isHovered || _flashTicks > 0 ? GlitterTheme.ElectricPurple : GlitterTheme.LavenderBorder;
                    textColor = GlitterTheme.DeepViolet;
                    break;

                case PurpleButtonVariant.Navigation:
                    if (_isActiveNav)
                    {
                        topColor = GlitterTheme.LilacSurface;
                        bottomColor = ColorTranslator.FromHtml("#E4D8FF");
                        borderColor = GlitterTheme.ElectricPurple;
                        textColor = GlitterTheme.DeepViolet;
                    }
                    else
                    {
                        topColor = _isHovered ? GlitterTheme.LavenderBackground : GlitterTheme.PearlCard;
                        bottomColor = _isHovered ? GlitterTheme.LilacSurface : GlitterTheme.PearlCard;
                        borderColor = _isHovered ? GlitterTheme.LavenderBorder : Color.Transparent;
                        textColor = GlitterTheme.PlumIndigoInk;
                    }
                    break;

                default:
                    topColor = _isPressed ? GlitterTheme.DeepViolet : (_isHovered ? GlitterTheme.OrchidPurple : GlitterTheme.ElectricPurple);
                    bottomColor = _isPressed ? ColorTranslator.FromHtml("#4C1D95") : (_isHovered ? GlitterTheme.RoyalViolet : GlitterTheme.DeepViolet);
                    borderColor = _flashTicks > 0 ? GlitterTheme.ChampagneGold : GlitterTheme.DeepViolet;
                    textColor = Color.White;
                    break;
            }

            if (!Enabled)
            {
                topColor = GlitterTheme.LilacSurface;
                bottomColor = GlitterTheme.LilacSurface;
                borderColor = GlitterTheme.LavenderBorder;
                textColor = GlitterTheme.MutedLavenderInk;
            }

            if (!_isPressed && Variant != PurpleButtonVariant.Navigation)
            {
                var shadowBounds = new Rectangle(bounds.X, bounds.Y + 2, bounds.Width, bounds.Height);
                using var shadowPath = GlitterTheme.CreateRoundedRect(shadowBounds, CornerRadius);
                using var shadowBrush = new SolidBrush(Color.FromArgb(35, GlitterTheme.DeepViolet));
                g.FillPath(shadowBrush, shadowPath);
            }

            using var path = GlitterTheme.CreateRoundedRect(bounds, CornerRadius);
            using var bgBrush = new LinearGradientBrush(bounds, topColor, bottomColor, LinearGradientMode.Vertical);
            g.FillPath(bgBrush, path);

            if (Variant == PurpleButtonVariant.Primary || Variant == PurpleButtonVariant.GoldAccent)
            {
                GlitterTheme.DrawGlossSheen(g, bounds, CornerRadius, Variant == PurpleButtonVariant.Primary ? 75 : 110);
            }

            if (borderColor != Color.Transparent)
            {
                using var borderPen = new Pen(borderColor, _flashTicks > 0 ? 2.2f : 1.4f);
                g.DrawPath(borderPen, path);
            }

            if (_flashTicks > 0 && Variant != PurpleButtonVariant.Navigation)
            {
                GlitterTheme.DrawFourPointSparkle(g, bounds.Right - 14, bounds.Top + 10, 6f, GlitterTheme.ChampagneGold);
            }

            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (Variant == PurpleButtonVariant.Navigation)
            {
                flags |= TextFormatFlags.Left;
                var textBounds = new Rectangle(bounds.X + 14, bounds.Y, bounds.Width - 20, bounds.Height);
                TextRenderer.DrawText(g, Text, Font, textBounds, textColor, flags);
            }
            else
            {
                flags |= TextFormatFlags.HorizontalCenter;
                TextRenderer.DrawText(g, Text, Font, bounds, textColor, flags);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _bounceTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
