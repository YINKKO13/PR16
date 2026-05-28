using System;

namespace PR16.Models
{
    public class Mag : Vrag
    {
        public Mag()
        {
            Imya = "Маг";
            HP = 25;
            Ataka = 15;
            Zashita = 2;
            Kartinka = "Images/mag.png";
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