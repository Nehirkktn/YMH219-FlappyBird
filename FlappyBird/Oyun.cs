namespace FlappyBird
{
    // Oyunun tüm durumunu (kuş, engeller, skor, hız) yöneten sınıf
    public class Oyun
    {
        public const int EkranGenislik = 400;
        public const int ZeminY = 550;
        private const int EngelSayisi = 3;
        private const int EngelAraligi = 220;

        private readonly Random rastgele = new Random();

        public Kus Kus { get; private set; }
        public List<Engel> Engeller { get; private set; }
        public int Skor { get; private set; }
        public int EnYuksekSkor { get; private set; }
        public int OyunHizi { get; private set; }
        public float YerCekimi { get; private set; }
        public float ZiplamaGucu { get; private set; }
        public bool OyunBitti { get; private set; }

        public Oyun()
        {
            YeniOyun();
        }

        public void YeniOyun()
        {
            Kus = new Kus(80, 250);
            Engeller = new List<Engel>();
            for (int i = 0; i < EngelSayisi; i++)
            {
                Engeller.Add(new Engel(EkranGenislik + i * EngelAraligi, RastgeleBoslukY()));
            }

            Skor = 0;
            OyunHizi = 4;
            YerCekimi = 0.5f;
            ZiplamaGucu = 8f;
            OyunBitti = false;
        }

        public void Zipla()
        {
            if (!OyunBitti)
            {
                Kus.Zipla(ZiplamaGucu);
            }
        }

        // Timer her tick'te bu metodu çağırır (oyun döngüsünün bir adımı)
        public void Guncelle()
        {
            if (OyunBitti)
            {
                return;
            }

            Kus.Guncelle(YerCekimi);

            foreach (Engel engel in Engeller)
            {
                engel.Hareket(OyunHizi);

                // Ekranın solundan çıkan engeli en sağdaki engelin arkasına taşı
                if (engel.X + Engel.Genislik < 0)
                {
                    engel.YenidenKonumla(EnSagdakiEngelX() + EngelAraligi, RastgeleBoslukY());
                }

                // Kuş engeli geçtiyse skor 1 artar
                if (!engel.Gecildi && engel.X + Engel.Genislik < Kus.X)
                {
                    engel.Gecildi = true;
                    Skor++;
                }
            }

            if (CarpismaVarMi())
            {
                OyunBitti = true;
                if (Skor > EnYuksekSkor)
                {
                    EnYuksekSkor = Skor;
                }
            }
        }

        private bool CarpismaVarMi()
        {
            Rectangle kus = Kus.Sinirlar();

            // Zemine veya tavana çarpma
            if (kus.Bottom >= ZeminY || kus.Top <= 0)
            {
                return true;
            }

            foreach (Engel engel in Engeller)
            {
                if (kus.IntersectsWith(engel.UstBoru()) || kus.IntersectsWith(engel.AltBoru(ZeminY)))
                {
                    return true;
                }
            }
            return false;
        }

        private int EnSagdakiEngelX()
        {
            int enBuyuk = 0;
            foreach (Engel engel in Engeller)
            {
                if (engel.X > enBuyuk)
                {
                    enBuyuk = engel.X;
                }
            }
            return enBuyuk;
        }

        private int RastgeleBoslukY()
        {
            return rastgele.Next(60, ZeminY - Engel.BoslukYuksekligi - 60);
        }
    }
}
