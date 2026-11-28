namespace FlappyBird
{
    // Üst ve alt borudan oluşan bir engel; aradaki boşluktan kuş geçer
    public class Engel
    {
        public const int Genislik = 60;
        public const int BoslukYuksekligi = 160;

        public int X { get; set; }
        public int BoslukY { get; private set; }   // boşluğun üst kenarı
        public bool Gecildi { get; set; }           // skor bir kez artsın diye

        public Engel(int x, int boslukY)
        {
            X = x;
            BoslukY = boslukY;
            Gecildi = false;
        }

        public void Hareket(int hiz)
        {
            X -= hiz;
        }

        // Ekranın sağına geri al, yeni boşluk konumu ver
        public void YenidenKonumla(int yeniX, int yeniBoslukY)
        {
            X = yeniX;
            BoslukY = yeniBoslukY;
            Gecildi = false;
        }

        public Rectangle UstBoru()
        {
            return new Rectangle(X, 0, Genislik, BoslukY);
        }

        public Rectangle AltBoru(int zeminY)
        {
            int ustKenar = BoslukY + BoslukYuksekligi;
            return new Rectangle(X, ustKenar, Genislik, zeminY - ustKenar);
        }
    }
}
