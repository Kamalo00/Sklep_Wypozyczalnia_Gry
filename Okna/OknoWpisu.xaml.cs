using System.Windows;
using System.Windows.Input;

namespace SklepGier_prosty.Okna
{
    public partial class OknoWpisu : Window
    {
        public string Wartosc => txtWpis.Text;


        public OknoWpisu(string tytul, string tresc)
        {
            InitializeComponent();
            this.Title = tytul;
            lblTresc.Text = tresc;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void btnAnuluj_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void txtWpis_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                this.DialogResult = true;
            }
        }

    }
}