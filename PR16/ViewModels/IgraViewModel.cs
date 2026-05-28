using PR16.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace PR16.ViewModels
{
    public class IgraViewModel : INotifyPropertyChanged
    {
        private Igrok igrok;
        private Random rnd;
        private ObservableCollection<Vrag> tekushieVragi;
        private bool igrokPropustitHod;

        public event PropertyChangedEventHandler PropertyChanged;

        public Igrok Igrok
        {
            get => igrok;
            set { igrok = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Vrag> TekushieVragi
        {
            get => tekushieVragi;
            set { tekushieVragi = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> LogSobytiy { get; set; }

        public string StatusBoy { get; set; }

        public string IzobrazheniePuti { get; set; }

        public bool VBoyu { get; set; }
        public bool SundukNayden { get; set; }
        public bool IgraOkonchena { get; set; }

        public string SravneniePredmetov { get; set; }

        public ICommand AtakaCommand { get; }
        public ICommand ZashitaCommand { get; }
        public ICommand NachatZanovoCommand { get; }
        public ICommand VzyatPredmetCommand { get; }
        public ICommand VybrositPredmetCommand { get; }

        private Predmet naydenniyPredmet;

        public IgraViewModel()
        {
            Igrok = new Igrok();
            rnd = new Random();
            TekushieVragi = new ObservableCollection<Vrag>();
            LogSobytiy = new ObservableCollection<string>();
            AtakaCommand = new RelayCommand(Atakovat, MozhnoAtakovat);
            ZashitaCommand = new RelayCommand(Zashishatsya, MozhnoZashishatsya);
            NachatZanovoCommand = new RelayCommand(NachatZanovo);
            VzyatPredmetCommand = new RelayCommand(VzyatPredmet, MozhnoVzyatPredmet);
            VybrositPredmetCommand = new RelayCommand(VybrositPredmet, MozhnoVybrositPredmet);

            SgenerirovatSobytie();
        }

        private void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void SgenerirovatSobytie()
        {
            if (Igrok.Zdorovie <= 0)
            {
                StatusBoy = "Поражение";
                IgraOkonchena = true;
                VBoyu = false;
                SundukNayden = false;
                IzobrazheniePuti = "pack://application:,,,/Images/gameover.png";
                OnPropertyChanged(nameof(StatusBoy));
                OnPropertyChanged(nameof(IgraOkonchena));
                OnPropertyChanged(nameof(VBoyu));
                OnPropertyChanged(nameof(SundukNayden));
                OnPropertyChanged(nameof(IzobrazheniePuti));
                return;
            }

            TekushieVragi.Clear();
            StatusBoy = "";
            IgraOkonchena = false;
            SundukNayden = false;
            VBoyu = false;
            SravneniePredmetov = "";

            int shans = rnd.Next(1, 101);

            if (Igrok.Etazh % 10 == 0)
            {
                Vrag boss = GenerirovatBossa();
                TekushieVragi.Add(boss);
                LogSobytiy.Insert(0, $"Этаж {Igrok.Etazh}. Встречен босс: {boss.Imya} HP:{boss.HP}");
                VBoyu = true;
                IzobrazheniePuti = "";
            }
            else if (shans <= 50)
            {
                int kolvoVragov = rnd.Next(1, 4);
                for (int i = 0; i < kolvoVragov; i++)
                {
                    Vrag vrag = GenerirovatObychnogoVraga();
                    TekushieVragi.Add(vrag);
                }
                string imena = string.Join(", ", TekushieVragi.Select(v => v.Imya));
                LogSobytiy.Insert(0, $"Этаж {Igrok.Etazh}. Враги: {imena}");
                VBoyu = true;
                IzobrazheniePuti = "";
            }
            else
            {
                naydenniyPredmet = GenerirovatPredmet();
                SundukNayden = true;
                IzobrazheniePuti = "pack://application:,,,/Images/chest.png";
                StatusBoy = "VyborPredmeta";
                SravneniePredmetov = PoluchitSravnenie(naydenniyPredmet);
                LogSobytiy.Insert(0, $"Этаж {Igrok.Etazh}. Найден сундук.");
            }

            OnPropertyChanged(nameof(TekushieVragi));
            OnPropertyChanged(nameof(VBoyu));
            OnPropertyChanged(nameof(SundukNayden));
            OnPropertyChanged(nameof(IzobrazheniePuti));
            OnPropertyChanged(nameof(StatusBoy));
            OnPropertyChanged(nameof(SravneniePredmetov));
        }

        private Vrag GenerirovatObychnogoVraga()
        {
            int tip = rnd.Next(1, 4);
            switch (tip)
            {
                case 1: return new Goblin();
                case 2: return new Skelet();
                default: return new Mag();
            }
        }

        private Vrag GenerirovatBossa()
        {
            int tip = rnd.Next(1, 5);
            switch (tip)
            {
                case 1: return new BossVVG();
                case 2: return new BossKovalskiy();
                case 3: return new BossArkhimagCPP();
                default: return new BossPestovCminusminus();
            }
        }

        private Predmet GenerirovatPredmet()
        {
            int tip = rnd.Next(1, 4);
            switch (tip)
            {
                case 1:
                    return new Oruzhie
                    {
                        Nazvanie = "Меч " + rnd.Next(1111, 9999),
                        Ataka = rnd.Next(15, 30)
                    };
                case 2:
                    return new Dospeh
                    {
                        Nazvanie = "Броня " + rnd.Next(2222, 8888),
                        Zashita = rnd.Next(5, 15)
                    };
                default:
                    return new ZelyeVosstanovleniya { Nazvanie = "Зелье здоровья" };
            }
        }

        private string PoluchitSravnenie(Predmet newPredmet)
        {
            if (newPredmet is Oruzhie newOruzh)
            {
                return $"Текущее оружие: {Igrok.TekusheeOruzhie.Nazvanie} (атака {Igrok.TekusheeOruzhie.Ataka})\n" +
                       $"Новое оружие: {newOruzh.Nazvanie} (атака {newOruzh.Ataka})";
            }
            else if (newPredmet is Dospeh newDospeh)
            {
                return $"Текущий доспех: {Igrok.TekushiyDospeh.Nazvanie} (защита {Igrok.TekushiyDospeh.Zashita})\n" +
                       $"Новый доспех: {newDospeh.Nazvanie} (защита {newDospeh.Zashita})";
            }
            else
            {
                return "Зелье восстановит здоровье полностью.";
            }
        }

        private void Atakovat(object param)
        {
            if (TekushieVragi.Count == 0) return;

            Vrag vrag = TekushieVragi[0];
            int uronIgroka = Igrok.TekusheeOruzhie.Ataka - vrag.Zashita;
            if (uronIgroka < 1) uronIgroka = 1;
            vrag.HP -= uronIgroka;
            LogSobytiy.Insert(0, $"Вы атаковали {vrag.Imya} на {uronIgroka} урона. У него осталось {vrag.HP} HP.");

            if (vrag.HP <= 0)
            {
                LogSobytiy.Insert(0, $"{vrag.Imya} повержен.");
                TekushieVragi.Remove(vrag);
                if (TekushieVragi.Count == 0)
                {
                    Igrok.Etazh++;
                    OnPropertyChanged(nameof(Igrok));
                    SgenerirovatSobytie();
                    return;
                }
            }

            HodVragov();
            ProveritSostoyanie();
        }

        private void HodVragov()
        {
            if (igrokPropustitHod)
            {
                igrokPropustitHod = false;
                LogSobytiy.Insert(0, "Вы пропустили ход из-за заморозки.");
                return;
            }

            foreach (var vrag in TekushieVragi.ToList())
            {
                bool propusk = false;
                vrag.PrimenitOsobennost(Igrok, ref propusk);
                if (propusk) igrokPropustitHod = true;
                LogSobytiy.Insert(0, $"{vrag.Imya} атакует вас. Ваше здоровье: {Igrok.Zdorovie}");
                if (Igrok.Zdorovie <= 0) break;
            }
        }

        private void Zashishatsya(object param)
        {
            if (TekushieVragi.Count == 0) return;

            int shansUklona = 40;
            int brosok = rnd.Next(1, 101);
            bool uklonilsya = brosok <= shansUklona;

            if (uklonilsya)
            {
                LogSobytiy.Insert(0, "Вы уклонились от атаки!");
                HodVragov();
            }
            else
            {
                int blokProcent = rnd.Next(70, 101);
                double koeffBloka = blokProcent / 100.0;
                int zashitaOtBroni = Igrok.TekushiyDospeh.Zashita;
                int umenshenie = (int)(zashitaOtBroni * koeffBloka);
                LogSobytiy.Insert(0, $"Блок {blokProcent}%. Урон уменьшен на {umenshenie}.");
                HodVragovSUchetomBloka(umenshenie);
            }

            ProveritSostoyanie();
        }

        private void HodVragovSUchetomBloka(int umenshenieUrona)
        {
            foreach (var vrag in TekushieVragi.ToList())
            {
                int uron = vrag.Ataka - umenshenieUrona;
                if (uron < 1) uron = 1;
                Igrok.PoluchitUron(uron);
                LogSobytiy.Insert(0, $"{vrag.Imya} наносит {uron} урона. Ваше здоровье: {Igrok.Zdorovie}");
                if (Igrok.Zdorovie <= 0) break;
            }
        }

        private void ProveritSostoyanie()
        {
            OnPropertyChanged(nameof(Igrok));
            if (Igrok.Zdorovie <= 0)
            {
                LogSobytiy.Insert(0, "Вы погибли...");
                StatusBoy = "Поражение";
                IgraOkonchena = true;
                VBoyu = false;
                SundukNayden = false;
                IzobrazheniePuti = "pack://application:,,,/Images/gameover.png";
                OnPropertyChanged(nameof(StatusBoy));
                OnPropertyChanged(nameof(IgraOkonchena));
                OnPropertyChanged(nameof(VBoyu));
                OnPropertyChanged(nameof(SundukNayden));
                OnPropertyChanged(nameof(IzobrazheniePuti));
            }
            else if (TekushieVragi.Count == 0)
            {
                Igrok.Etazh++;
                SgenerirovatSobytie();
            }
        }

        private bool MozhnoAtakovat(object param)
        {
            return TekushieVragi != null && TekushieVragi.Count > 0 && StatusBoy != "VyborPredmeta" && Igrok.Zdorovie > 0;
        }

        private bool MozhnoZashishatsya(object param)
        {
            return MozhnoAtakovat(param);
        }

        private void VzyatPredmet(object param)
        {
            if (naydenniyPredmet is ZelyeVosstanovleniya)
            {
                Igrok.VylechitPolnostyu();
                LogSobytiy.Insert(0, "Вы выпили зелье и полностью восстановили здоровье.");
            }
            else if (naydenniyPredmet is Oruzhie newOruzh)
            {
                Igrok.TekusheeOruzhie = newOruzh;
                LogSobytiy.Insert(0, $"Вы взяли оружие: {newOruzh.Nazvanie}.");
            }
            else if (naydenniyPredmet is Dospeh newDospeh)
            {
                Igrok.TekushiyDospeh = newDospeh;
                LogSobytiy.Insert(0, $"Вы надели доспех: {newDospeh.Nazvanie}.");
            }

            naydenniyPredmet = null;
            Igrok.Etazh++;
            SgenerirovatSobytie();
        }

        private void VybrositPredmet(object param)
        {
            naydenniyPredmet = null;
            LogSobytiy.Insert(0, "Вы выбросили предмет.");
            Igrok.Etazh++;
            SgenerirovatSobytie();
        }

        private bool MozhnoVzyatPredmet(object param)
        {
            return StatusBoy == "VyborPredmeta" && naydenniyPredmet != null;
        }

        private bool MozhnoVybrositPredmet(object param)
        {
            return MozhnoVzyatPredmet(param);
        }

        private void NachatZanovo(object param)
        {
            Igrok = new Igrok();
            LogSobytiy.Clear();
            TekushieVragi.Clear();
            SgenerirovatSobytie();
            OnPropertyChanged(nameof(Igrok));
        }
    }
}