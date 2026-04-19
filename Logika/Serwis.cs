using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SklepGier_prosty.Dane;

namespace SklepGier_prosty.Logika
{
    public class Serwis
    {
        
        public List<Uzytkownik> PobierzWszystkichGraczy()
        {
            using var db = new BazaDanych();
            return db.Uzytkownicy.Include(u => u.Profil).ToList();
        }

        public List<Gra> PobierzWszystkieGry()
        {
            using var db = new BazaDanych();
            return db.Gry.ToList();
        }

        public List<Zakup> PobierzZakupyUzytkownika(int idUzytkownika)
        {
            using var db = new BazaDanych();
            return db.Zakupy
                     .Include(z => z.Gra)
                     .Where(z => z.ID_Uzytkownika == idUzytkownika)
                     .ToList();
        }

        public List<Wypozyczenie> PobierzWypozyczeniaUzytkownika(int idUzytkownika)
        {
            using var db = new BazaDanych();
            return db.Wypozyczenia
                     .Include(w => w.Gra)
                     .Where(w => w.ID_Uzytkownika == idUzytkownika)
                     .ToList();
        }



        public void DodajGre(Gra gra)
        {
            using var db = new BazaDanych();
            db.Gry.Add(gra);
            db.SaveChanges();
        }

        public void AktualizujGre(Gra gra)
        {
            using var db = new BazaDanych();
            db.Gry.Update(gra);
            db.SaveChanges();
        }

        public void UsunGre(int idGry)
        {
            using var db = new BazaDanych();
            var gra = db.Gry.Find(idGry);

            if (gra != null)
            {
                var wypozyczenia = db.Wypozyczenia.Where(w => w.ID_Gry == idGry);
                db.Wypozyczenia.RemoveRange(wypozyczenia);

                var zakupy = db.Zakupy.Where(z => z.ID_Gry == idGry);
                db.Zakupy.RemoveRange(zakupy);

                db.Gry.Remove(gra);
                db.SaveChanges();
            }
        }

        public void DodajSaldo(int idUzytkownika, decimal kwota)
        {
            using var db = new BazaDanych();
            var profil = db.Profile.FirstOrDefault(p => p.ID_Uzytkownika == idUzytkownika);
            if (profil != null)
            {
                profil.Saldo += kwota;
                db.SaveChanges();
            }
        }

        public decimal ObliczKosztWypozyczenia(decimal cenaGry, int dni)
        {
            return Math.Round(cenaGry * 0.1m * dni, 2);
        }

        public (bool, string) KupGre(int idUzytkownika, int idGry)
        {
            using var db = new BazaDanych();

            bool czyJuzKupiona = db.Zakupy.Any(z => z.ID_Uzytkownika == idUzytkownika && z.ID_Gry == idGry);
            if (czyJuzKupiona) return (false, "Już posiadasz tę grę w swojej bibliotece!");

            var gra = db.Gry.Find(idGry);
            var profil = db.Profile.FirstOrDefault(p => p.ID_Uzytkownika == idUzytkownika);

            if (gra == null || profil == null) return (false, "Błąd systemu.");
            if (profil.Saldo < gra.Cena) return (false, "Brak środków!");

            profil.Saldo -= gra.Cena;
            db.Zakupy.Add(new Zakup
            {
                ID_Uzytkownika = idUzytkownika,
                ID_Gry = idGry,
                Cena_Zakupu = gra.Cena,
                Data_Zakupu = DateTime.Now
            });

            db.SaveChanges();
            return (true, "Zakupiono pomyślnie!");
        }

        public (bool, string) WypozyczGre(int idUzytkownika, int idGry, int dni, decimal koszt)
        {
            using var db = new BazaDanych();

            bool czyJuzKupiona = db.Zakupy.Any(z => z.ID_Uzytkownika == idUzytkownika && z.ID_Gry == idGry);
            if (czyJuzKupiona) return (false, "Nie możesz wypożyczyć gry, którą już posiadasz na własność!");

            bool czyAktualnieWypozyczona = db.Wypozyczenia.Any(w =>
                w.ID_Uzytkownika == idUzytkownika &&
                w.ID_Gry == idGry &&
                w.Data_Oddania > DateTime.Now);

            if (czyAktualnieWypozyczona) return (false, "Masz już aktywne wypożyczenie tej gry!");

            var profil = db.Profile.FirstOrDefault(p => p.ID_Uzytkownika == idUzytkownika);

            if (profil == null) return (false, "Błąd systemu.");
            if (profil.Saldo < koszt) return (false, "Brak środków na wypożyczenie!");

            profil.Saldo -= koszt;
            db.Wypozyczenia.Add(new Wypozyczenie
            {
                ID_Uzytkownika = idUzytkownika,
                ID_Gry = idGry,
                Cena_Wypozyczenia = koszt,
                Data_Wypozyczenia = DateTime.Now,
                Okres_Dni = dni,
                Data_Oddania = DateTime.Now.AddDays(dni)
            });

            db.SaveChanges();
            return (true, "Wypożyczono pomyślnie!");
        }

        public (bool, string) ZwrocGre(int idWypozyczenia)
        {
            using var db = new BazaDanych();
            var wypozyczenie = db.Wypozyczenia.Find(idWypozyczenia);

            if (wypozyczenie != null)
            {
                db.Wypozyczenia.Remove(wypozyczenie);
                db.SaveChanges();
                return (true, "Gra została zwrócona pomyślnie!");
            }

            return (false, "Nie znaleziono takiego wypożyczenia w systemie.");
        }

       
    }
}