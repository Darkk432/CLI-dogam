using System.Text.RegularExpressions;

List<Tour> tours = [];

const string FilePath = "..\\..\\..\\data\\tours.csv";
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var tmp = sr.ReadLine().Split(',');
    tours.Add(new()
    {
        Nev = tmp[0],
        Hegyseg = tmp[1],
        Datum = Convert.ToDateTime(tmp[2]),
        Tav_km = float.Parse(tmp[3].Replace('.', ',')),
        Szint_m = int.Parse(tmp[4]),
        Letszam = int.Parse(tmp[5]),
        Vezeto = tmp[6]
    });
}

// 1. feladat
var mennyi = tours.Count();
Console.WriteLine($"Túrák száma: {mennyi} db");

// 2. feladat
var ossz = tours.Sum(p => p.Letszam);
Console.WriteLine($"Összes résztvevő: {ossz} fő");

// 3. feladat
var leghossz = tours.MaxBy(p => p.Tav_km);
Console.WriteLine($"A leghosszabb túra: {leghossz.Hegyseg} (Börzsöny), {leghossz.Datum}, {leghossz.Tav_km,0} km, {leghossz.Szint_m} szint, {leghossz.Letszam}, Túravezető : {leghossz.Vezeto}");

// 4. feladat
var atlag = tours.Average(p => p.Tav_km);
Console.WriteLine($"Az átlagos táv: {atlag,0} km");

// 5. feladat
var nagyobb = tours.Any(p => p.Letszam > 30);
Console.WriteLine($"{(nagyobb ? "volt" : "nincs") } olyan túra, amelyen 30 főnél többen vettek részt.");

// 6. feladat
var legfeljebb = tours.Where(p => p.Tav_km <= 10).OrderBy(p => p.Tav_km);
Console.WriteLine("A legfeljebb 10km - es túrák:");
foreach(var leg in legfeljebb)
{
    Console.WriteLine($"{leg.Nev}: {leg.Tav_km,0} km");
}

// 7. feladat
var hegy = tours.GroupBy(p => p.Hegyseg).OrderByDescending(p => p.Count()).ThenBy(p => p.Key);
Console.WriteLine("Hegységenként a túrák száma:");
foreach (var ha in hegy)
{
    Console.WriteLine($"{ha.Key}: {ha.Count()} db");
}

// 8. feladat
var hegysegossz = tours.GroupBy(p => p.Hegyseg).OrderByDescending(p => p.Sum(p => p.Letszam));
Console.WriteLine("Hegységenként a résztvevők száma:");
foreach (var he in hegysegossz)
{
    Console.WriteLine($"{he.Key}: {he.Sum(p => p.Letszam)} fő");
}

// 9. feladat
var vezetomax = tours.GroupBy(p => p.Vezeto).OrderBy(p => p.Key);
Console.WriteLine("Túravezetőnként a leghosszabb túra:");
foreach (var ve in vezetomax)
{
    var max = ve.MaxBy(p => p.Tav_km);
    Console.WriteLine($"{ve.Key}: {max.Nev} ({max.Tav_km,0} km)");
}