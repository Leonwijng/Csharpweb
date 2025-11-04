using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.IO;

public class BestelModel : PageModel
{
    [BindProperty(SupportsGet = true)] public string? naam { get; set; }
    
    public string Naam { get; set; } = "";
    public string Type { get; set; } = "";
    public string Beschrijving { get; set; } = "";
    public double Prijs { get; set; }
    public string Afbeelding { get; set; } = "";

    [BindProperty] public string? klant { get; set; }
    [BindProperty] public string? adres { get; set; }
    [BindProperty] public string? woonplaats { get; set; }

    public void OnGet()
    {
        if (string.IsNullOrEmpty(naam)) return;
        
        Naam = naam;
        
        var connectionString = "Data Source=Data/LekkerZitten.db";
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sql = "SELECT type, omschijving, prijs FROM meubels WHERE naam = @naam";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@naam", naam);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Type = reader.GetString(0);
            Beschrijving = reader.GetString(1);
            Prijs = reader.GetDouble(2);
            Afbeelding = $"{naam}.jpg";
        }
    }

    public IActionResult OnPost()
    {
        var info = new { Bank = naam ?? "", Klant = klant ?? "", Adres = adres ?? "", Woonplaats = woonplaats ?? "" };
        HttpContext.Session.SetString("bestelling", JsonSerializer.Serialize(info));
        return RedirectToPage("/Index");
    }
}