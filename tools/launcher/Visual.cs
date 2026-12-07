using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ServidorMine
{
    /// <summary>Cores do chat do Minecraft (os códigos §).</summary>
    static class Mc
    {
        public static readonly Color White = Color.FromArgb(255, 255, 255);
        public static readonly Color Gray = Color.FromArgb(221, 221, 221);
        public static readonly Color DarkGray = Color.FromArgb(170, 170, 170);
        public static readonly Color Aqua = Color.FromArgb(85, 255, 255);
        public static readonly Color Green = Color.FromArgb(85, 255, 85);
        public static readonly Color Yellow = Color.FromArgb(255, 255, 85);
        public static readonly Color Gold = Color.FromArgb(255, 170, 0);
        public static readonly Color Red = Color.FromArgb(255, 85, 85);
        public static readonly Color Purple = Color.FromArgb(255, 85, 255);
        public static readonly Color Box = Color.FromArgb(12, 12, 12);
        public static readonly Color Field = Color.FromArgb(20, 20, 20);
    }

    /// <summary>Texturas 16x16 desenhadas por código (sem arquivos de imagem), ampliadas pixel a pixel.</summary>
    static class Tex
    {
        static Bitmap Noise(int scale, int seed, Color[] palette, float darken)
        {
            Random rnd = new Random(seed);
            Bitmap bmp = new Bitmap(16 * scale, 16 * scale);
            using (Graphics g = Graphics.FromImage(bmp))
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 16; x++)
                    {
                        Color c = palette[rnd.Next(palette.Length)];
                        c = Color.FromArgb((int)(c.R * (1 - darken)), (int)(c.G * (1 - darken)), (int)(c.B * (1 - darken)));
                        using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, x * scale, y * scale, scale, scale);
                    }
            return bmp;
        }

        static readonly Color[] DirtPalette = {
            Color.FromArgb(134, 96, 67), Color.FromArgb(121, 85, 58), Color.FromArgb(150, 108, 74),
            Color.FromArgb(89, 61, 41), Color.FromArgb(115, 83, 59), Color.FromArgb(185, 133, 92)
        };
        static readonly Color[] StonePalette = {
            Color.FromArgb(127, 127, 127), Color.FromArgb(116, 116, 116), Color.FromArgb(143, 143, 143),
            Color.FromArgb(104, 104, 104), Color.FromArgb(136, 136, 136), Color.FromArgb(120, 120, 120)
        };
        static readonly Color[] GrassPalette = {
            Color.FromArgb(89, 166, 48), Color.FromArgb(106, 178, 61), Color.FromArgb(74, 140, 40), Color.FromArgb(121, 192, 72)
        };

        public static Bitmap Dirt(int scale, float darken) { return Noise(scale, 7, DirtPalette, darken); }
        public static Bitmap Stone(int scale) { return Noise(scale, 3, StonePalette, 0f); }

        public static Bitmap GrassBlock(int scale)
        {
            Bitmap bmp = Noise(scale, 11, DirtPalette, 0f);
            Random rnd = new Random(5);
            using (Graphics g = Graphics.FromImage(bmp))
                for (int x = 0; x < 16; x++)
                {
                    int depth = 3 + rnd.Next(3);
                    for (int y = 0; y < depth; y++)
                        using (SolidBrush b = new SolidBrush(GrassPalette[rnd.Next(GrassPalette.Length)]))
                            g.FillRectangle(b, x * scale, y * scale, scale, scale);
                }
            return bmp;
        }

        static Icon icon;
        public static Icon Icone
        {
            get
            {
                if (icon == null) icon = Icon.FromHandle(GrassBlock(2).GetHicon());
                return icon;
            }
        }
    }

    /// <summary>Usa uma fonte "pixelada" de Minecraft se estiver instalada; senão uma fonte forte do Windows.</summary>
    static class McFont
    {
        static string family;
        public static Font Get(float size)
        {
            if (family == null)
            {
                family = "Segoe UI Semibold";
                using (System.Drawing.Text.InstalledFontCollection fonts = new System.Drawing.Text.InstalledFontCollection())
                    foreach (string want in new string[] { "Minecraftia", "Minecraft", "Monocraft", "Minecraft Ten", "Press Start 2P" })
                        if (fonts.Families.Any(f => f.Name.Equals(want, StringComparison.OrdinalIgnoreCase))) { family = want; break; }
            }
            return new Font(family, size, family == "Segoe UI Semibold" ? FontStyle.Bold : FontStyle.Regular);
        }

        // texto com a sombra do Minecraft (cor a 25%, deslocada para baixo/direita)
        public static void DrawShadowed(Graphics g, string text, Font font, Color color, Rectangle rect, TextFormatFlags flags)
        {
            Color shadow = Color.FromArgb(color.R / 4, color.G / 4, color.B / 4);
            Rectangle s = rect; s.Offset(2, 2);
            TextRenderer.DrawText(g, text, font, s, shadow, flags);
            TextRenderer.DrawText(g, text, font, rect, color, flags);
        }
    }

    /// <summary>Botão no estilo do Minecraft: pedra, borda preta, relevo; ao passar o mouse a borda e o texto acendem.
    /// Com Aba = true vira uma aba (a selecionada fica clara e com texto amarelo).</summary>
    class McButton : Control
    {
        static Bitmap stone;
        bool hover, down, selecionado;
        public Color Accent = Color.White;
        public bool Aba;

        public bool Selecionado { get { return selecionado; } set { selecionado = value; Invalidate(); } }

        public McButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = McFont.Get(10.5f);
            Cursor = Cursors.Hand;
            if (stone == null) stone = Tex.Stone(3);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = ClientRectangle;
            g.FillRectangle(Brushes.Black, r);
            Rectangle inner = new Rectangle(2, 2, r.Width - 4, r.Height - 4);
            if (Enabled)
            {
                using (TextureBrush tb = new TextureBrush(stone)) g.FillRectangle(tb, inner);
                if (Aba && !selecionado) using (SolidBrush dim = new SolidBrush(Color.FromArgb(110, 0, 0, 0))) g.FillRectangle(dim, inner);
                if (hover) using (SolidBrush tint = new SolidBrush(Color.FromArgb(70, 120, 140, 255))) g.FillRectangle(tint, inner);
                using (SolidBrush light = new SolidBrush(Color.FromArgb(down ? 30 : 90, 255, 255, 255)))
                {
                    g.FillRectangle(light, inner.X, inner.Y, inner.Width, 2);
                    g.FillRectangle(light, inner.X, inner.Y, 2, inner.Height);
                }
                using (SolidBrush dark = new SolidBrush(Color.FromArgb(down ? 140 : 100, 0, 0, 0)))
                {
                    g.FillRectangle(dark, inner.X, inner.Bottom - 3, inner.Width, 3);
                    g.FillRectangle(dark, inner.Right - 2, inner.Y, 2, inner.Height);
                }
                if (hover || (Aba && selecionado)) using (Pen p = new Pen(Color.White, 2)) g.DrawRectangle(p, 1, 1, r.Width - 2, r.Height - 2);
            }
            else
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(44, 44, 44))) g.FillRectangle(b, inner);
            }
            Color text = !Enabled ? Color.FromArgb(150, 150, 150)
                : hover || (Aba && selecionado) ? Color.FromArgb(255, 255, 160)
                : Aba ? Mc.Gray : Accent;
            Rectangle tr = r; if (down) tr.Offset(1, 1); tr.Offset(0, -1);
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            if (Enabled) McFont.DrawShadowed(g, Text, Font, text, tr, flags);
            else TextRenderer.DrawText(g, Text, Font, tr, text, flags);
        }
    }

    /// <summary>Texto com sombra, transparente sobre o fundo de terra.</summary>
    class ShadowLabel : Control
    {
        public ShadowLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = McFont.Get(10f);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Size s = TextRenderer.MeasureText(Text ?? "", Font);
            Size = new Size(s.Width + 6, s.Height + 4);
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnFontChanged(EventArgs e) { OnTextChanged(e); base.OnFontChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            McFont.DrawShadowed(e.Graphics, Text, Font, ForeColor, new Rectangle(0, 0, Width - 2, Height - 2), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Topo: "SERVIDOR MINE" com textura de pedra, frase amarela pulsando, status, sinal de conexão e estatísticas.</summary>
    class TitlePanel : Control
    {
        static Bitmap stone, grass;
        static readonly string[] Splashes = {
            "Slimefun no Folia!", "27 addons!", "Agora com Networks!", "Multithread!", "Feito no Brasil!",
            "Tem até galinha genética!", "Infinity Expansion!", "Bora minerar!", "Também tem backup!"
        };
        readonly string splash;
        readonly Timer anim;
        double t;
        string statusText = "Desligado";
        Color statusColor = Color.Gray;
        string detalhe = "";
        int bars;
        bool blinking;

        public TitlePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            if (stone == null) { stone = Tex.Stone(4); grass = Tex.GrassBlock(4); }
            splash = Splashes[new Random().Next(Splashes.Length)];
            anim = new Timer { Interval = 60 };
            anim.Tick += delegate { t += 0.06; Invalidate(new Rectangle(0, 0, Math.Max(1, Width - 300), Height)); };
            anim.Start();
        }

        public void SetStatus(string text, Color color, int signalBars, bool blink)
        {
            if (text == statusText && color == statusColor && signalBars == bars && blink == blinking) return;
            statusText = text; statusColor = color; bars = signalBars; blinking = blink;
            Invalidate();
        }

        public void SetDetalhe(string text)
        {
            if (text == detalhe) return;
            detalhe = text;
            Invalidate(new Rectangle(Width - 420, 0, 420, Height));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // faixa de grama no topo
            using (TextureBrush tb = new TextureBrush(grass)) g.FillRectangle(tb, 0, 0, Width, 10);
            g.FillRectangle(Brushes.Black, 0, 10, Width, 2);

            // título com letras de pedra e contorno preto
            RectangleF titleBounds;
            using (GraphicsPath path = new GraphicsPath())
            {
                FontFamily fam;
                try { fam = new FontFamily("Arial Black"); } catch (Exception) { fam = FontFamily.GenericSansSerif; }
                path.AddString("SERVIDOR MINE", fam, (int)FontStyle.Bold, 46f, new Point(24, 22), StringFormat.GenericDefault);
                titleBounds = path.GetBounds();
                using (Matrix m = new Matrix())
                {
                    m.Translate(5, 5);
                    using (GraphicsPath shadow = (GraphicsPath)path.Clone())
                    {
                        shadow.Transform(m);
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.FillPath(sb, shadow);
                    }
                }
                using (TextureBrush tb = new TextureBrush(stone)) g.FillPath(tb, path);
                using (Pen outline = new Pen(Color.FromArgb(30, 30, 30), 3f)) g.DrawPath(outline, path);
            }

            using (Font sub = McFont.Get(10.5f))
                McFont.DrawShadowed(g, "Slimefun + 27 addons  ·  Folia 26.3  ·  launcher v" + Programa.Versao, sub, Mc.Gray, new Rectangle(28, 84, 600, 24), TextFormatFlags.Left | TextFormatFlags.SingleLine);

            // frase amarela inclinada, pulsando como a da tela inicial do jogo
            float scale = 1f + 0.06f * (float)Math.Abs(Math.Sin(t * 3));
            GraphicsState st = g.Save();
            g.TranslateTransform(titleBounds.Right - 10, titleBounds.Bottom - 6);
            g.RotateTransform(-14);
            g.ScaleTransform(scale, scale);
            using (Font sf = McFont.Get(13f))
            {
                Size sz = TextRenderer.MeasureText(splash, sf);
                McFont.DrawShadowed(g, splash, sf, Mc.Yellow, new Rectangle(-sz.Width / 2, -sz.Height / 2, sz.Width + 4, sz.Height + 4), TextFormatFlags.Left | TextFormatFlags.SingleLine);
            }
            g.Restore(st);

            // status + sinal de conexão (como na lista de servidores do jogo) + estatísticas
            bool show = !blinking || Math.Sin(t * 6) > -0.3;
            using (Font f = McFont.Get(14f))
                if (show) McFont.DrawShadowed(g, statusText, f, statusColor, new Rectangle(Width - 420, 26, 350, 30), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            int bx = Width - 56;
            for (int i = 0; i < 5; i++)
            {
                int h = 6 + i * 5;
                Rectangle bar = new Rectangle(bx + i * 7, 52 - h, 5, h);
                g.FillRectangle(Brushes.Black, bar.X + 1, bar.Y + 1, bar.Width, bar.Height);
                Color c = i < bars ? (bars >= 5 ? Mc.Green : Mc.Yellow) : Color.FromArgb(70, 70, 70);
                using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, bar);
            }
            if (detalhe != "")
                using (Font f = McFont.Get(10f))
                    McFont.DrawShadowed(g, detalhe, f, Mc.Gray, new Rectangle(Width - 520, 62, 500, 22), TextFormatFlags.Right | TextFormatFlags.SingleLine);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) anim.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Caixa preta com borda (como os menus/chat do jogo) em volta de um conteúdo.</summary>
    class McFrame : Panel
    {
        public McFrame(Control conteudo)
        {
            BackColor = Color.Black;
            Padding = new Padding(3);
            conteudo.Dock = DockStyle.Fill;
            Controls.Add(conteudo);
        }
    }
}
