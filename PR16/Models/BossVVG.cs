using System;

namespace PR16.Models
{
    public class BossVVG : Vrag
    {
        public BossVVG()
        {
            Imya = "ВВГ";
            HP = (int)(30 * 2.0);
            Ataka = (int)(12 * 1.5);
            Zashita = (int)(3 * 1.2);
            Kartinka = "Images/boss_vvg.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            Random rnd = new Random();
            if (rnd.Next(1, 101) <= 30)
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