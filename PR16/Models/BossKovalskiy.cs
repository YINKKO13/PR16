namespace PR16.Models
{
    public class BossKovalskiy : Vrag
    {
        public BossKovalskiy()
        {
            Imya = "Ковальский";
            HP = (int)(40 * 2.5);
            Ataka = (int)(10 * 1.3);
            Zashita = (int)(5 * 1.4);
            Kartinka = "pack://application:,,,/Images/boss_kovalskiy.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            igrok.PoluchitUron(Ataka);
        }
    }
}