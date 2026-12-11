using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ_Ajandek
{
    public class Ajandek
    {
        public string Kod { get; set; }
        public string Megnevezes { get; set; }
        public string Kategoria { get; set; }
        public int Egysegar { get; set; }
        public int KeszletDb { get; set; }
        public Ajandek(string sor)
        {
            string[] adatok = sor.Split(';');
            Kod = adatok[0];
            Megnevezes = adatok[1];
            Kategoria = adatok[2];
            Egysegar = int.Parse(adatok[3]);
            KeszletDb = int.Parse(adatok[4]);
        }
        public int KeszletErtek()
        {
            return Egysegar * KeszletDb;

        }
        public bool KategoriaEgyezik(string keresettKategoria)
        {
            return Kategoria.ToLower() == keresettKategoria.ToLower();

        }
        public override string ToString()
        {
            return $"[{Kod}] {Megnevezes} ({Kategoria}) - Ár: {Egysegar} Ft | Készlet: {KeszletDb} db";
        }
    }
}
