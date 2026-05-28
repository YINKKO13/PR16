namespace PR16.Models
{
    public class Igrok
    {
        public int Zdorovie { get; set; }
        public Oruzhie TekusheeOruzhie { get; set; }
        public Dospeh TekushiyDospeh { get; set; }
        public int Etazh { get; set; }

        public Igrok()
        {
            Zdorovie = 100;
            TekusheeOruzhie = new Oruzhie { Nazvanie = "Кулаки", Ataka = 8 };
            TekushiyDospeh = new Dospeh { Nazvanie = "Одежда", Zashita = 0 };
            Etazh = 1;
        }

        public void PoluchitUron(int uron)
        {
            Zdorovie -= uron;
            if (Zdorovie < 0) Zdorovie = 0;
        }

        public void VylechitPolnostyu()
        {
            Zdorovie = 100;
        }
    }
}