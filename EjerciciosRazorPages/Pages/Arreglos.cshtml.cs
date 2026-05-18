using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages;

public class Arreglos : PageModel
{
    public int[] Numeros { get; set; } = new int[20];
    public int[] NumerosOrdenados { get; set; } = new int[20];
    public int Suma { get; set; }
    public double Promedio { get; set; }
    public List<int> Modas { get; set; } = new();
    public double Mediana { get; set; }

    public void OnGet()
    {
        Random rnd = new Random();
        
        for (int i = 0; i < 20; i++)
        {
            Numeros[i] = rnd.Next(0, 101); 
        }

        Suma = Numeros.Sum();
        Promedio = Numeros.Average();

        Array.Copy(Numeros, NumerosOrdenados, 20);
        Array.Sort(NumerosOrdenados);

        Mediana = (NumerosOrdenados[9] + NumerosOrdenados[10]) / 2.0;

        var grupos = Numeros.GroupBy(v => v);
        int maxFrecuencia = grupos.Max(g => g.Count());
        
        if (maxFrecuencia > 1) 
        {
            Modas = grupos.Where(g => g.Count() == maxFrecuencia).Select(g => g.Key).ToList();
        }
    }
}