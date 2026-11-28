namespace FlappyBird
{
    public class Kus
    {
        public const int Boyut = 30;

        public int X { get; private set; }
        public float Y { get; private set; }
        public float DikeyHiz { get; private set; }

        public Kus(int x, float y)
        {
            X = x;
            Y = y;
            DikeyHiz = 0;
        }

        // Yukarı zıplama: dikey hızı negatif yap (ekranda yukarı = Y azalır)
        public void Zipla(float ziplamaGucu)
        {
            DikeyHiz = -ziplamaGucu;
        }

        // Her timer tick'inde yer çekimi hızı artırır, hız da konumu değiştirir
        public void Guncelle(float yerCekimi)
        {
            DikeyHiz += yerCekimi;
            Y += DikeyHiz;
        }

        public Rectangle Sinirlar()
        {
            return new Rectangle(X, (int)Y, Boyut, Boyut);
        }
    }
}
