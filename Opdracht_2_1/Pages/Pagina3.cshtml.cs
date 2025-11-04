using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class Pagina3Model : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int A { get; set; }
    [BindProperty(SupportsGet = true)]
    public int B { get; set; }
    public void OnGet(){}
}