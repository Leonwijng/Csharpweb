using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class IndexModel : PageModel
{
    public record Bank(int ArtikelNummer, string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    public record BestelInfo(string Bank, string Klant, string Adres, string Woonplaats);
    
    public List<Bank> Banken { get; set; } = new();
    public BestelInfo? Bestelling { get; set; }

    public void OnGet()
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "LekkerZitten.db");
        if (!System.IO.File.Exists(dbPath)) return;

        using var con = new SqliteConnection($"Data Source={dbPath}");
        con.Open();
        // Tabel 'meubels' met kolommen: artikelnr, naam, type, omschijving, prijs
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT artikelnr, naam, type, omschijving, prijs FROM meubels";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            var art = rd.GetInt32(0);
            var naam = rd.GetString(1);
            var type = rd.GetString(2);
            var beschrijving = rd.GetString(3);
            var prijs = rd.GetDecimal(4);
            var afbeelding = $"{naam}.jpg"; // Map naam naar afbeelding
            Banken.Add(new Bank(art, naam, type, beschrijving, prijs, afbeelding));
        }
        
        // Check voor bestelbevestiging in Session
        var json = HttpContext.Session.GetString("bestelling");
        if (!string.IsNullOrWhiteSpace(json))
        {
            Bestelling = JsonSerializer.Deserialize<BestelInfo>(json);
            HttpContext.Session.Remove("bestelling");
        }
    }
}