using LINQ_Ajandek;

//3. feladat

//A) Beolvasás és listázás
List<Ajandek> ajandekok = new List<Ajandek>();
if (File.Exists("ajandekok.txt"))
{
    foreach (string sor in File.ReadAllLines("ajandekok.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor)) continue;
        else
        {
            Ajandek aktajandek = new Ajandek(sor);
            ajandekok.Add(aktajandek);
            Console.WriteLine(aktajandek);
        }
    }
}

//B) Karácsonyi raktárstatisztikák
//LINQ műveletek
int osszdb = ajandekok.Sum(a => a.KeszletDb);
double atlagar = ajandekok.Average(a => a.Egysegar);
int legolcsobb = ajandekok.Min(a => a.Egysegar);
int legtobbdb = ajandekok.Max(a => a.KeszletDb);
int jatekkat = ajandekok.Count(a => a.Kategoria == "Játék");
bool vandraga = ajandekok.Any(a => a.Egysegar > 20000);

//Kiírások
Console.WriteLine("\nRaktártatisztikák");
Console.WriteLine($"Összes ajándék a raktárban: {osszdb} db");
Console.WriteLine($"Átlagos egységár: {atlagar:N0} Ft");
Console.WriteLine($"Legolcsóbb ajándék ára: {legolcsobb:N0} Ft");
Console.WriteLine($"Legnagyobb készletmennyiség: {legtobbdb} db");
Console.WriteLine($"Játék kategóriájú termékek száma: {jatekkat} db");
Console.WriteLine($"Van 20 000 Ft feletti ajándék? {(vandraga ? "Igen" : "Nem")}");

//C) Interaktív kategóriakereső és készletérték-számítás
Console.WriteLine("\nKategória kereső");
Console.Write("Add meg a keresett ajándék kategóriát: ");
string keresett = Console.ReadLine();
bool talalat = false;
foreach (Ajandek a in ajandekok)
{
    if (a.KategoriaEgyezik(keresett))
    {
        talalat = true;
        Console.WriteLine($"- [{a.Kod}] {a.Megnevezes} ->  Teljes készletérték: {a.KeszletErtek():N0} Ft");
    }
}
if (!talalat)
{
    Console.WriteLine("Nincs ilyen kategóriájú ajándék.");
}

//D) Szűrés és fájlba írás
List<string> ajandekoktxtbe = new List<string>();
foreach (Ajandek a in ajandekok)
{
    if (a.KeszletDb >= 60)
    {
        ajandekoktxtbe.Add(a.ToString());
    }
}
int kiirdb = ajandekoktxtbe.Count;
if (kiirdb > 0)
{
    File.WriteAllLines("boseges_keszlet.txt", ajandekoktxtbe);
    Console.WriteLine($"\nSikeresen elmentve {kiirdb} db legalább 60 darabos készletű ajándék a 'boseges_keszlet.txt' fájlba.");
}