using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class IndexModel : PageModel
{
    public record Bank(string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    public List<Bank> Banken { get; set; } = new();

    [BindProperty(SupportsGet = true)] public string? naam { get; set; }
    [BindProperty(SupportsGet = true)] public string? klant { get; set; }
    [BindProperty(SupportsGet = true)] public string? adres { get; set; }
    [BindProperty(SupportsGet = true)] public string? woonplaats { get; set; }

    public string? Bevestiging { get; set; }

    public void OnGet()
    {
        // Load banken
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Banken.txt");
        if (System.IO.File.Exists(path))
        {
            foreach (var line in System.IO.File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                var parts = line.Split(';');
                if (parts.Length >= 5 && decimal.TryParse(parts[3], out var prijs))
                {
                    Banken.Add(new Bank(parts[0], parts[1], parts[2], prijs, parts[4]));
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(naam) && !string.IsNullOrWhiteSpace(klant))
        {
            Bevestiging = $"Bedankt {klant}! Je hebt de {naam} besteld. Levering volgt.";
        }
    }
}