using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Oyun oyun = new Oyun();
        private readonly System.Windows.Forms.Timer zamanlayici =
            new System.Windows.Forms.Timer { Interval = 20 };
        private readonly Label lblYeniOyun = new Label
        {
            Text = "YENİ OYUN",
            Size = new Size(220, 60),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand,
            Visible = false
        };

        public Form1()
        {
            InitializeComponent();
            Text = "Flappy Bird";
            ClientSize = new Size(Oyun.Boyut, Oyun.Boyut);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            DoubleBuffered = true;
            KeyPreview = true;
            Controls.Add(lblYeniOyun);

            KeyDown += Form1_KeyDown;
            lblYeniOyun.Click += (s, e) => YeniOyun();
            zamanlayici.Tick += Zamanlayici_Tick;
            zamanlayici.Start();
        }

        private void YeniOyun()
        {
            oyun.Sifirla();
            lblYeniOyun.Visible = false;
            Invalidate();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
                oyun.Zipla();
            else if (e.KeyCode == Keys.R && oyun.Durum == OyunDurumu.Bitti)
                YeniOyun();
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            oyun.Guncelle();

            if (oyun.Durum == OyunDurumu.Bitti)
            {
                lblYeniOyun.Location = new Point(
                    (ClientSize.Width - lblYeniOyun.Width) / 2,
                    ClientSize.Height * 2 / 3);
                lblYeniOyun.Visible = true;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.ScaleTransform(ClientSize.Width / (float)Oyun.Boyut,
                             ClientSize.Height / (float)Oyun.Boyut);
            g.Clear(Color.LightSkyBlue);

            foreach (Engel engel in oyun.Engeller)
            {
                g.FillRectangle(Brushes.SeaGreen, engel.UstAlan);
                g.FillRectangle(Brushes.SeaGreen, engel.AltAlan);
            }

            g.FillRectangle(Brushes.SandyBrown, 0, Oyun.ZeminY,
                Oyun.Boyut, Oyun.Boyut - Oyun.ZeminY);
            g.FillEllipse(Brushes.OrangeRed, oyun.Oyuncu.Alan);

            YaziCiz(g, $"Skor: {oyun.Skor}", 20);

            if (oyun.Durum == OyunDurumu.Bekliyor)
                YaziCiz(g, "Başlamak için BOŞLUK", 180);
            else if (oyun.Durum == OyunDurumu.Bitti)
                YaziCiz(g, "GAME OVER", 250);
        }

        private void YaziCiz(Graphics g, string yazi, float y)
        {
            using var font = new Font("Segoe UI", 32, FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(yazi, font, Brushes.Black, Oyun.Boyut / 2f, y, format);
        }
    }
}