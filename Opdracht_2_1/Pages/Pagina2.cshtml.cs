using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class Pagina2Model : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int A { get; set; }

    public void OnGet(){}
}