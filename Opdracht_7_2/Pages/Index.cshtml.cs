using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.IO;

public class IndexModel : PageModel
{
    public record Bank(int ArtikelNummer, string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    public List<Bank> Banken { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ok { get; set; }
    public string? Melding { get; set; }

    public void OnGet()
    {
        if (!string.IsNullOrWhiteSpace(ok))
            Melding = "Bestelling is opgeslagen in de database.";

        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "LekkerZitten.db");
        if (!System.IO.File.Exists(dbPath)) return;
        using var con = new SqliteConnection($"Data Source={dbPath}");
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT artikelnr, naam, type, omschijving, prijs FROM meubels";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            var naam = rd.GetString(1);
            var afbeelding = $"{naam}.jpg";
            Banken.Add(new Bank(rd.GetInt32(0), naam, rd.GetString(2), rd.GetString(3), rd.GetDecimal(4), afbeelding));
        }
    }
}