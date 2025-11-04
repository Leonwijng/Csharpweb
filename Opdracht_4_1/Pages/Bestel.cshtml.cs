using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class BestelModel : PageModel
{
    public record Bank(string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    public Bank? GeselecteerdeBank { get; set; }

    [BindProperty(SupportsGet = true)] public string? naam { get; set; }
    [BindProperty] public string? klant { get; set; }
    [BindProperty] public string? adres { get; set; }
    [BindProperty] public string? woonplaats { get; set; }

    public void OnGet()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Banken.txt");
        if (!System.IO.File.Exists(path)) return;
        foreach (var line in System.IO.File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
            var parts = line.Split(';');
            if (parts.Length >= 5 && decimal.TryParse(parts[3], out var prijs))
            {
                if (string.Equals(parts[0], naam, System.StringComparison.OrdinalIgnoreCase))
                {
                    GeselecteerdeBank = new Bank(parts[0], parts[1], parts[2], prijs, parts[4]);
                    break;
                }
            }
        }
    }

    public IActionResult OnPost()
    {
        var info = new { Bank = naam ?? "", Klant = klant ?? "", Adres = adres ?? "", Woonplaats = woonplaats ?? "" };
        HttpContext.Session.SetString("bestelling", JsonSerializer.Serialize(info));
        return RedirectToPage("/Index");
    }
}