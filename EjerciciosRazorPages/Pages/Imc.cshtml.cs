using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages;

public class Imc : PageModel
{
    [BindProperty]
    public double Peso { get; set; }

    [BindProperty]
    public double Altura { get; set; }

    public double? ResultadoImc { get; set; }
    public string Clasificacion { get; set; } = string.Empty;
    public string ImagenUrl { get; set; } = string.Empty;

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (Altura > 0 && Peso > 0)
        {
            ResultadoImc = Peso / Math.Pow(Altura, 2);

            if (ResultadoImc < 18)
            {
                Clasificacion = "Peso Bajo";
                ImagenUrl = "images/pesoBajo.jpg"; 
            }
            else if (ResultadoImc >= 18 && ResultadoImc < 25)
            {
                Clasificacion = "Peso Normal";
                ImagenUrl = "images/pesoNormal.png";
            }
            else if (ResultadoImc >= 25 && ResultadoImc < 27)
            {
                Clasificacion = "Sobre peso";
                ImagenUrl = "images/sobrePeso.png";
            }
            else if (ResultadoImc >= 27 && ResultadoImc < 30)
            {
                Clasificacion = "Obesidad grado I";
                ImagenUrl = "images/obesidaI.png";
            }
            else if (ResultadoImc >= 30 && ResultadoImc < 40)
            {
                Clasificacion = "Obesidad grado II";
                ImagenUrl = "images/obesidaII.png";
            }
            else if (ResultadoImc >= 40)
            {
                Clasificacion = "Obesidad grado III";
                ImagenUrl = "images/obesidadIII.png";
            }
        }
        return Page();
    }
}