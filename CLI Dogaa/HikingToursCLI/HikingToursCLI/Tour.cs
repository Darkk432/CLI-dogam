class Tour
{

    public string Nev { get; set; }
    public string Hegyseg { get; set; }
    public DateTime Datum { get; set; }
    public float Tav_km { get; set; }
    public int Szint_m { get; set; }
    public int Letszam { get; set; }
    public string Vezeto { get; set; }

    public override string ToString() =>
        $"\tA túra neve {Nev}\n" +
        $"\tHegység: {Hegyseg}\n" +
        $"\tA túra napja {Datum}\n" +
        $"\tA túra hossza kilométerben: {Tav_km:0.0}/100\n" +
        $"\tA szintemelkedés száma: {Szint_m}" +
        $"\tA résztvevők száma: {Letszam}" +
        $"\tA túravezető neve {Vezeto}";
}