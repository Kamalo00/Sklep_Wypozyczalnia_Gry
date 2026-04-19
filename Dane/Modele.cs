using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SklepGier_prosty.Dane
{
    public class Uzytkownik
    {
        [Key]
        public int ID_Uzytkownika { get; set; }
        public string Login { get; set; }
        public string Haslo { get; set; }
        public string Rola { get; set; }
        public Profil Profil { get; set; }
    }

    public class Profil
    {
        [Key]
        public int ID_Profilu { get; set; }
        public int ID_Uzytkownika { get; set; }
        public string Pseudonim { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Adres { get; set; }
        public string Kod_Pocztowy { get; set; }
        public decimal Saldo { get; set; }
        public DateTime Data_Zalozenia_Konta { get; set; }
        public Uzytkownik Uzytkownik { get; set; }
    }

    public class Gra
    {
        [Key]
        public int ID_Gry { get; set; }
        public string Nazwa_Gry { get; set; }
        public string Rodzaj_Gry { get; set; }
        public decimal Cena { get; set; }
        public string Platforma { get; set; }
        public string Producent { get; set; }
        public DateTime? Data_Wydania { get; set; }
        public List<Zakup> Zakupy { get; set; }
        public List<Wypozyczenie> Wypozyczenia { get; set; }
    }

    public class Zakup
    {
        [Key]
        public int ID_Zakupu { get; set; }
        public int ID_Uzytkownika { get; set; }
        public int ID_Gry { get; set; }
        public DateTime Data_Zakupu { get; set; }
        public decimal Cena_Zakupu { get; set; }
        public Gra Gra { get; set; }
    }

    public class Wypozyczenie
    {
        [Key]
        public int ID_Wypozyczenia { get; set; }
        public int ID_Uzytkownika { get; set; }
        public int ID_Gry { get; set; }
        public DateTime Data_Wypozyczenia { get; set; }
        public DateTime? Data_Oddania { get; set; }
        public int Okres_Dni { get; set; }
        public decimal Cena_Wypozyczenia { get; set; }
        public Gra Gra { get; set; }
    }
}