using System;

namespace PR16.Models
{
    public class BossPestovCminusminus : Vrag
    {
        public BossPestovCminusminus()
        {
            Imya = "Пестов С––";
            HP = (int)(40 * 1.3);
            Ataka = (int)(10 * 1.8);
            Zashita = (int)(5 * 0.6);
            Kartinka = "pack://application:,,,/Images/boss_pestovcminusminus.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            Random rnd = new Random();
            igrok.PoluchitUron(Ataka);
            if (rnd.Next(1, 101) <= 15)
            {
                igrokPropustilHod = true;
            }
        }
    }
}