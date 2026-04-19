using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using SklepGier_prosty.Dane;

namespace SklepGier_prosty.Okna
{
    public partial class OknoGry : Window
    {
        public Gra Gra { get; private set; }


        public OknoGry()
        {
            InitializeComponent();
            Gra = new Gra();
        }

        public OknoGry(Gra istniejacaGra)
        {
            InitializeComponent();
            Gra = istniejacaGra;

            txtTytul.Text = istniejacaGra.Nazwa_Gry;
            txtGatunek.Text = istniejacaGra.Rodzaj_Gry;
            txtCena.Text = istniejacaGra.Cena.ToString("F2");
            txtPlatforma.Text = istniejacaGra.Platforma;
            txtProducent.Text = istniejacaGra.Producent;
            dpDataWydania.SelectedDate = istniejacaGra.Data_Wydania;
        }



        private void btnZapisz_Click(object sender, RoutedEventArgs e)
        {
            List<string> brakujacePola = new List<string>();

            if (string.IsNullOrWhiteSpace(txtTytul.Text)) brakujacePola.Add("- Tytuł gry");
            if (string.IsNullOrWhiteSpace(txtGatunek.Text)) brakujacePola.Add("- Gatunek/Rodzaj");
            if (string.IsNullOrWhiteSpace(txtPlatforma.Text)) brakujacePola.Add("- Platforma");
            if (string.IsNullOrWhiteSpace(txtProducent.Text)) brakujacePola.Add("- Producent");
            if (dpDataWydania.SelectedDate == null) brakujacePola.Add("- Data wydania");

            string patternCena = @"^\d+([.,]\d{1,2})?$";
            bool cenaPoprawna = Regex.IsMatch(txtCena.Text.Trim(), patternCena);

            if (string.IsNullOrWhiteSpace(txtCena.Text))
                brakujacePola.Add("- Cena (pole puste)");
            else if (!cenaPoprawna)
                brakujacePola.Add("- Cena (niepoprawny format, np. 59.99)");

            if (brakujacePola.Count > 0)
            {
                string komunikat = "Pola oznaczone jako [Wymagane] muszą zostać wypełnione:\n\n" +
                                   string.Join("\n", brakujacePola);
                MessageBox.Show(komunikat, "Brakujące dane", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string oczyszczonaCena = txtCena.Text.Replace(',', '.');
            decimal.TryParse(oczyszczonaCena, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cena);

            Gra.Nazwa_Gry = txtTytul.Text.Trim();
            Gra.Rodzaj_Gry = txtGatunek.Text.Trim();
            Gra.Cena = cena;
            Gra.Platforma = txtPlatforma.Text.Trim();
            Gra.Producent = txtProducent.Text.Trim();
            Gra.Data_Wydania = dpDataWydania.SelectedDate;

            this.DialogResult = true;
        }

        private void btnAnuluj_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

    }
}