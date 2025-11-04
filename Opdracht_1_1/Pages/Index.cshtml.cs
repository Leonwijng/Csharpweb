using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Naam { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? StudentNummer { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Leeftijd { get; set; }

    public void OnGet() { }
}