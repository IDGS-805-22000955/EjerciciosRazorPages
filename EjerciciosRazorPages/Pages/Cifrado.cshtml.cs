using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace EjerciciosRazorPages.Pages;

public class Cifrado : PageModel
{
    [BindProperty]
    public string Mensaje { get; set; } = string.Empty;

    [BindProperty]
    public int Desplazamiento { get; set; }

    [BindProperty]
    public string Accion { get; set; } = "Codificar";

    public string Resultado { get; set; } = string.Empty;

    private readonly char[] Alfabeto = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'X', 'Y', 'Z' };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!string.IsNullOrEmpty(Mensaje) && Desplazamiento > 0)
        {
            Mensaje = Mensaje.ToUpper();
            StringBuilder sb = new StringBuilder();

            foreach (char c in Mensaje)
            {
                int index = Array.IndexOf(Alfabeto, c);
                if (index != -1)
                {
                    int nuevoIndice;
                    if (Accion == "Codificar")
                    {
                        nuevoIndice = (index + Desplazamiento) % 25;
                    }
                    else 
                    {
                        nuevoIndice = (index - Desplazamiento) % 25;
                        if (nuevoIndice < 0) nuevoIndice += 25;
                    }
                    sb.Append(Alfabeto[nuevoIndice]);
                }
                else
                {
                    sb.Append(c); 
                }
            }
            Resultado = sb.ToString();
        }
        return Page();
    }
}