namespace PR16.Models
{
    public abstract class Vrag
    {
        public string Imya { get; set; }
        public int HP { get; set; }
        public int Ataka { get; set; }
        public int Zashita { get; set; }
        public string Kartinka { get; set; }

        public abstract void PrimenitOsobennost(Igrok igrok, ref bool igrokPropustilHod);
    }
}