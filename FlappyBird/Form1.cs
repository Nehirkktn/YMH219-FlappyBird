namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Oyun oyun = new Oyun();

        public Form1()
        {
            InitializeComponent();
            // Titremeyi engellemek için çizimi önce bellekte yap
            DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            oyunTimer.Start();
        }

        // Oyun döngüsü: durumu güncelle, ekranı yeniden çiz
        private void oyunTimer_Tick(object sender, EventArgs e)
        {
            oyun.Guncelle();
            if (oyun.OyunBitti)
            {
                oyunTimer.Stop();
            }
            Invalidate();   // Paint olayını tetikler
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                oyun.Zipla();
            }
            else if (e.KeyCode == Keys.R && oyun.OyunBitti)
            {
                YenidenBaslat();
            }
        }

        private void YenidenBaslat()
        {
            oyun.YeniOyun();
            oyunTimer.Start();
            Invalidate();
        }

        private void menuYeniOyun_Click(object sender, EventArgs e)
        {
            YenidenBaslat();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Oyun alanı menünün altından başlasın
            g.TranslateTransform(0, menuStrip1.Height);

            // Gökyüzü ve zemin
            g.Clear(Color.SkyBlue);
            g.FillRectangle(Brushes.SaddleBrown, 0, Oyun.ZeminY, Oyun.EkranGenislik, 50);

            // Engeller
            foreach (Engel engel in oyun.Engeller)
            {
                g.FillRectangle(Brushes.ForestGreen, engel.UstBoru());
                g.FillRectangle(Brushes.ForestGreen, engel.AltBoru(Oyun.ZeminY));
            }

            // Kuş
            g.FillEllipse(Brushes.Gold, oyun.Kus.Sinirlar());
            g.DrawEllipse(Pens.Black, oyun.Kus.Sinirlar());

            // Skor
            using (Font font = new Font("Segoe UI", 16, FontStyle.Bold))
            {
                g.DrawString("Skor: " + oyun.Skor, font, Brushes.White, 10, 10);
                g.DrawString("En Yüksek: " + oyun.EnYuksekSkor, font, Brushes.White, 10, 40);
            }

            if (oyun.OyunBitti)
            {
                using (Font buyuk = new Font("Segoe UI", 32, FontStyle.Bold))
                using (Font kucuk = new Font("Segoe UI", 12))
                {
                    g.DrawString("GAME OVER", buyuk, Brushes.Red, 75, 220);
                    g.DrawString("Yeniden başlamak için R veya F2", kucuk, Brushes.Black, 85, 280);
                }
            }
        }
    }
}
