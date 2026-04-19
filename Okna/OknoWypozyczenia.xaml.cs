using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SklepGier_prosty.Logika;

namespace SklepGier_prosty.Okna
{
    public partial class OknoWypozyczenia : Window
    {
        private readonly Serwis _serwis;
        private readonly decimal _cenaGry;
        private readonly decimal _saldoGracza;

        public int WybraneDni { get; private set; }
        public decimal ObliczonyKoszt { get; private set; }


        public OknoWypozyczenia(string nazwaGry, decimal cenaGry, decimal saldo, Serwis serwis)
        {
            InitializeComponent();

            _serwis = serwis;
            _cenaGry = cenaGry;
            _saldoGracza = saldo;

            lblNazwaGry.Text = nazwaGry;
            lblCenaGry.Text = $"Cena zakupu gry: {cenaGry:F2} PLN";
            lblSaldo.Text = $"Twoje saldo: {saldo:F2} PLN";

            txtDni.Text = "7";
        }



        private void txtDni_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lblKoszt == null) return;

            if (!int.TryParse(txtDni.Text, out int dni) || dni <= 0)
            {
                lblKoszt.Text = "Wpisz liczbę dni";
                lblTermin.Text = "";
                lblSaldoPo.Text = "";
                btnPotwierdzWypozyczenie.IsEnabled = false;
                return;
            }

            decimal koszt = _serwis.ObliczKosztWypozyczenia(_cenaGry, dni);
            decimal saldoPo = _saldoGracza - koszt;

            lblKoszt.Text = $"Koszt wypożyczenia: {koszt:F2} PLN";
            lblTermin.Text = $"Termin zwrotu: {DateTime.Now.AddDays(dni):yyyy-MM-dd}  ({dni} dni)";
            lblSaldoPo.Text = $"Saldo po wypożyczeniu: {saldoPo:F2} PLN";

            lblSaldoPo.Foreground = saldoPo < 0 ? Brushes.Red : Brushes.DarkGreen;
            btnPotwierdzWypozyczenie.IsEnabled = saldoPo >= 0;
        }



        private void btnSkrot_Click(object sender, RoutedEventArgs e)
        {
            txtDni.Text = ((Button)sender).Tag.ToString();
        }

        private void btnWypozycz_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtDni.Text, out int dni) || dni <= 0)
            {
                MessageBox.Show("Wpisz poprawną liczbę dni.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WybraneDni = dni;
            ObliczonyKoszt = _serwis.ObliczKosztWypozyczenia(_cenaGry, dni);
            this.DialogResult = true;
        }

        private void btnAnuluj_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

    }
}