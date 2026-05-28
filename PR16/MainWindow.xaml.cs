using PR16.ViewModels;
using PR16.Views;
using System.Windows;

namespace PR16
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var vm = DataContext as IgraViewModel;
            vm.PropertyChanged += Vm_PropertyChanged;
        }

        private void Vm_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IgraOkonchena")
            {
                var vm = sender as IgraViewModel;
                if (vm.IgraOkonchena)
                {
                    GameOverWindow gameOver = new GameOverWindow();
                    gameOver.Show();
                    this.Close();
                }
            }
        }
    }
}