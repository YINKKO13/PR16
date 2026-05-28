namespace PR16.Models
{
    public class Skelet : Vrag
    {
        public Skelet()
        {
            Imya = "Скелет";
            HP = 40;
            Ataka = 10;
            Zashita = 5;
            Kartinka = "Images/skelet.png";
        }

        public override void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod)
        {
            igrok.PoluchitUron(Ataka);
        }
    }
}