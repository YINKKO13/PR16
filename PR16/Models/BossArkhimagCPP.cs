using System;

namespace PR16.Models
{
    public class BossArkhimagCPP : Vrag
    {
        public BossArkhimagCPP()
        {
            Imya = "Архимаг C++";
            HP = (int)(25 * 1.8);
            Ataka = (int)(15 * 1.6);
            Zashita = (int)(2 * 1.1);
            Kartinka = "pack://application:,,,/Images/boss_arkhimagcpp.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            Random rnd = new Random();
            igrok.PoluchitUron(Ataka);
            if (rnd.Next(1, 101) <= 25)
            {
                igrokPropustilHod = true;
            }
        }
    }
}