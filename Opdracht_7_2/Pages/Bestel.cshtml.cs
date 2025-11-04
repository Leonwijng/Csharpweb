using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.IO;

public class BestelModel : PageModel
{
    public record Bank(int ArtikelNummer, string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    [BindProperty(SupportsGet = true)] public int artikelnummer { get; set; }
    public Bank? GeselecteerdeBank { get; set; }

    [BindProperty] public string? klantnaam { get; set; }
    [BindProperty] public string? adres { get; set; }
    [BindProperty] public string? woonplaats { get; set; }

    public void OnGet()
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "LekkerZitten.db");
        if (!System.IO.File.Exists(dbPath)) return;
        using var con = new SqliteConnection($"Data Source={dbPath}");
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT artikelnr, naam, type, omschijving, prijs FROM meubels WHERE artikelnr=@art";
        cmd.Parameters.AddWithValue("@art", artikelnummer);
        using var rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            var naam = rd.GetString(1);
            var afbeelding = $"{naam}.jpg";
            GeselecteerdeBank = new Bank(rd.GetInt32(0), naam, rd.GetString(2), rd.GetString(3), rd.GetDecimal(4), afbeelding);
        }
    }

    public IActionResult OnPost()
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "LekkerZitten.db");
        if (!System.IO.File.Exists(dbPath)) return RedirectToPage("/Index");

        using var con = new SqliteConnection($"Data Source={dbPath}");
        con.Open();

        // INSERT in tabel bestellingen(id, artikelnummer, klantnaam, adres, woonplaats, besteldatum)
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO bestellingen (artikelnummer, klantnaam, adres, woonplaats, besteldatum) VALUES (@a, @k, @ad, @w, date('now'))";
        cmd.Parameters.AddWithValue("@a", artikelnummer);
        cmd.Parameters.AddWithValue("@k", klantnaam ?? "");
        cmd.Parameters.AddWithValue("@ad", adres ?? "");
        cmd.Parameters.AddWithValue("@w", woonplaats ?? "");
        cmd.ExecuteNonQuery();

        return RedirectToPage("/Index", new { ok = "1" });
    }
}