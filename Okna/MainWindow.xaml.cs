using System;
using System.Windows;
using System.Windows.Controls;
using SklepGier_prosty.Dane;
using SklepGier_prosty.Logika;

namespace SklepGier_prosty.Okna
{
    public partial class MainWindow : Window
    {
        private readonly Serwis _serwis = new Serwis();
        private int _idWybranegoGracza = 0;
        private string _rolaWybranegoGracza = "";

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => WczytajListeGraczy();
        }


        private void WczytajListeGraczy()
        {
            try
            {
                var zapamietaneId = cmbGracze.SelectedValue;
                var gracze = _serwis.PobierzWszystkichGraczy();

                cmbGracze.SelectionChanged -= cmbGracze_SelectionChanged;
                cmbGracze.ItemsSource = gracze;
                cmbGracze.DisplayMemberPath = "Profil.Pseudonim";
                cmbGracze.SelectedValuePath = "ID_Uzytkownika";

                if (zapamietaneId != null)
                    cmbGracze.SelectedValue = zapamietaneId;
                else if (cmbGracze.Items.Count > 0)
                    cmbGracze.SelectedIndex = 0;

                cmbGracze.SelectionChanged += cmbGracze_SelectionChanged;
                AktualizujDaneWybranegoUzytkownika();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd bazy: " + ex.Message);
            }
        }

        private void AktualizujDaneWybranegoUzytkownika()
        {
            if (cmbGracze.SelectedItem is Uzytkownik u)
            {
                _idWybranegoGracza = u.ID_Uzytkownika;
                _rolaWybranegoGracza = u.Rola;
                lblNick.Content = $"Nick: {u.Profil?.Pseudonim}";
                lblSaldo.Content = $"Saldo: {u.Profil?.Saldo:F2} PLN";

                DostosujWidokRoli();
                OdswiezUI();
            }
        }

        private void OdswiezUI()
        {
            tabelaKatalogu.ItemsSource = _serwis.PobierzWszystkieGry();

            if (_idWybranegoGracza > 0)
            {
                var zakupy = _serwis.PobierzZakupyUzytkownika(_idWybranegoGracza);
                var wypozyczenia = _serwis.PobierzWypozyczeniaUzytkownika(_idWybranegoGracza);

                tabelaZakupow.ItemsSource = zakupy;
                tabelaWypozyczen.ItemsSource = wypozyczenia;

                lblZakupione.Content = $"Zakupione gry ({zakupy.Count})";
                lblWypozyczone.Content = $"Wypożyczone gry ({wypozyczenia.Count})";
            }
        }

        private void DostosujWidokRoli()
        {
            bool czyAdmin = _rolaWybranegoGracza == "Admin";
            grpAdmin.Visibility = czyAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        


        private void cmbGracze_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AktualizujDaneWybranegoUzytkownika();
        }

        private void tabelaKatalogu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool czyZaznaczono = tabelaKatalogu.SelectedItem != null;

            btnEdytuj.IsEnabled = czyZaznaczono;
            btnUsun.IsEnabled = czyZaznaczono;
            btnKup.IsEnabled = czyZaznaczono;
            btnWypozycz.IsEnabled = czyZaznaczono;
        }

        private void tabelaWypozyczen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (btnZwroc != null)
            {
                btnZwroc.IsEnabled = tabelaWypozyczen.SelectedItem != null;
            }
        }




        private void btnDodajSaldo_Click(object sender, RoutedEventArgs e)
        {
            var okno = new OknoWpisu("Doładowanie", "Podaj kwotę doładowania:");
            if (okno.ShowDialog() == true && decimal.TryParse(okno.Wartosc, out decimal kwota))
            {
                _serwis.DodajSaldo(_idWybranegoGracza, kwota);
                WczytajListeGraczy();
            }
        }

        private void btnKupGre_Click(object sender, RoutedEventArgs e)
        {
            if (tabelaKatalogu.SelectedItem is Gra gra)
            {
                var (sukces, msg) = _serwis.KupGre(_idWybranegoGracza, gra.ID_Gry);
                MessageBox.Show(msg);

                if (sukces) WczytajListeGraczy();
            }
        }

        private void btnWypozyczGre_Click(object sender, RoutedEventArgs e)
        {
            if (tabelaKatalogu.SelectedItem is Gra gra)
            {
                decimal aktualneSaldo = 0;
                if (cmbGracze.SelectedItem is Uzytkownik u && u.Profil != null)
                {
                    aktualneSaldo = u.Profil.Saldo;
                }

                var okno = new OknoWypozyczenia(gra.Nazwa_Gry, gra.Cena, aktualneSaldo, _serwis);
                if (okno.ShowDialog() == true)
                {
                    var (sukces, msg) = _serwis.WypozyczGre(_idWybranegoGracza, gra.ID_Gry, okno.WybraneDni, okno.ObliczonyKoszt);
                    MessageBox.Show(msg);

                    if (sukces) WczytajListeGraczy();
                }
            }
        }

        private void btnZwrocGre_Click(object sender, RoutedEventArgs e)
        {
            if (tabelaWypozyczen.SelectedItem is Wypozyczenie wyp)
            {
                if (MessageBox.Show($"Czy na pewno chcesz zwrócić grę: {wyp.Gra.Nazwa_Gry}?", "Potwierdź zwrot", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    var (sukces, msg) = _serwis.ZwrocGre(wyp.ID_Wypozyczenia);
                    MessageBox.Show(msg);

                    if (sukces) OdswiezUI();
                }
            }
        }

    


        private void btnDodajGre_Click(object sender, RoutedEventArgs e)
        {
            var okno = new OknoGry();
            if (okno.ShowDialog() == true)
            {
                _serwis.DodajGre(okno.Gra);
                OdswiezUI();
            }
        }

        private void btnEdytujGre_Click(object sender, RoutedEventArgs e)
        {
            if (tabelaKatalogu.SelectedItem is Gra gra)
            {
                var okno = new OknoGry(gra);
                if (okno.ShowDialog() == true)
                {
                    _serwis.AktualizujGre(okno.Gra);
                    OdswiezUI();
                }
            }
        }

        private void btnUsunGre_Click(object sender, RoutedEventArgs e)
        {
            if (tabelaKatalogu.SelectedItem is Gra gra)
            {
                if (MessageBox.Show("Na pewno chcesz usunąć tę grę?", "Potwierdź", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _serwis.UsunGre(gra.ID_Gry);
                    OdswiezUI();
                }
            }
        }

    }
}