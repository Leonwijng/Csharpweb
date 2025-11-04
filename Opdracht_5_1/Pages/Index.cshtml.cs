using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.IO;

public class IndexModel : PageModel
{
    public record Bank(string Naam, string Type, string Beschrijving, decimal Prijs, string Afbeelding);
    public record BestelInfo(string Bank, string Klant, string Adres, string Woonplaats);
    
    public List<Bank> Banken { get; set; } = new();
    public BestelInfo? Bestelling { get; set; }
    public DateTime Besteldatum { get; set; }
    public DateTime Leverdatum { get; set; }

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

        // Check for order confirmation
        var json = HttpContext.Session.GetString("bestelling");
        if (!string.IsNullOrWhiteSpace(json))
        {
            Bestelling = JsonSerializer.Deserialize<BestelInfo>(json);
            HttpContext.Session.Remove("bestelling");
            Besteldatum = DateTime.Today;
            Leverdatum = Besteldatum.AddDays(7*6);
        }
    }
}