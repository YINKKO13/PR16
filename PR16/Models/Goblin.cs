using System;

namespace PR16.Models
{
    public class Goblin : Vrag
    {
        public Goblin()
        {
            Imya = "Гоблин";
            HP = 30;
            Ataka = 12;
            Zashita = 3;
            Kartinka = "Images/goblin.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            Random rnd = new Random();
            if (rnd.Next(1, 101) <= 20)
            {
                int uron = Ataka * 2;
                igrok.PoluchitUron(uron);
            }
            else
            {
                igrok.PoluchitUron(Ataka);
            }
        }
    }
}