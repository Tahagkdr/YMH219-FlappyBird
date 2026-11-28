using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace FlappyBird
{
    public enum OyunDurumu { Bekliyor, Oynaniyor, Bitti }

    // Oyuncunun konumu ve hareketi
    public class Kus
    {
        public const int Boyut = 30;
        public float X { get; } = 100;
        public float Y { get; private set; } = 250;
        private float dikeyHiz;

        public RectangleF Alan => new RectangleF(X, Y, Boyut, Boyut);

        public void Zipla() => dikeyHiz = -8;

        public void Guncelle()
        {
            dikeyHiz += 0.5f; // yer çekimi
            Y += dikeyHiz;

            if (Y < 0)
            {
                Y = 0;
                dikeyHiz = 0;
            }
        }
    }

    // Üst ve alt parçadan oluşan engel
    public class Engel
    {
        public const int Genislik = 70;
        public const int Bosluk = 170;
        public float X { get; set; }
        public int BoslukY { get; private set; }
        public bool Gecildi { get; set; }

        public RectangleF UstAlan => new RectangleF(X, 0, Genislik, BoslukY);
        public RectangleF AltAlan => new RectangleF(X, BoslukY + Bosluk,
            Genislik, Oyun.ZeminY - BoslukY - Bosluk);

        public void Yerlestir(float x, Random rastgele)
        {
            X = x;
            BoslukY = rastgele.Next(60, 320);
            Gecildi = false;
        }
    }

    // Oyunun kuralları, skoru ve durumu
    public class Oyun
    {
        public const int Boyut = 600;
        public const int ZeminY = 550;
        private const int EngelAraligi = 250;
        private readonly Random rastgele = new Random();

        public Kus Oyuncu { get; private set; } = new Kus();
        public List<Engel> Engeller { get; } = new List<Engel>();
        public int Skor { get; private set; }
        public int Hiz => Math.Min(7, 3 + Skor / 5);
        public OyunDurumu Durum { get; private set; }

        public Oyun() => Sifirla();

        public void Sifirla()
        {
            Oyuncu = new Kus();
            Engeller.Clear();

            for (int i = 0; i < 3; i++)
            {
                var engel = new Engel();
                engel.Yerlestir(Boyut + i * EngelAraligi, rastgele);
                Engeller.Add(engel);
            }

            Skor = 0;
            Durum = OyunDurumu.Bekliyor;
        }

        public void Zipla()
        {
            if (Durum == OyunDurumu.Bitti)
                return;

            Durum = OyunDurumu.Oynaniyor;
            Oyuncu.Zipla();
        }

        public void Guncelle()
        {
            if (Durum != OyunDurumu.Oynaniyor)
                return;

            Oyuncu.Guncelle();

            foreach (Engel engel in Engeller)
            {
                engel.X -= Hiz;

                if (!engel.Gecildi && engel.X + Engel.Genislik < Oyuncu.X)
                {
                    engel.Gecildi = true;
                    Skor++;
                }

                // Ekrandan çıkan engel en sağa taşınır
                if (engel.X + Engel.Genislik < 0)
                    engel.Yerlestir(Engeller.Max(e => e.X) + EngelAraligi, rastgele);
            }

            bool zemin = Oyuncu.Y + Kus.Boyut >= ZeminY;
            bool carpti = Engeller.Any(e =>
                Oyuncu.Alan.IntersectsWith(e.UstAlan) ||
                Oyuncu.Alan.IntersectsWith(e.AltAlan));

            if (zemin || carpti)
                Durum = OyunDurumu.Bitti;
        }
    }
}