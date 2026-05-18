using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages;

public class Binomio : PageModel
{
    [BindProperty] 
    public double A { get; set; }
    [BindProperty] 
    public double B { get; set; }
    [BindProperty] 
    public double X { get; set; }
    [BindProperty] 
    public double Y { get; set; }
    [BindProperty] 
    public int N { get; set; } 

    public double? ResultadoTotal { get; set; }
    public List<string> Terminos { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (N >= 0)
        {
            double sum = 0;
            for (int k = 0; k <= N; k++)
            {
                double combinacion = Factorial(N) / (Factorial(k) * Factorial(N - k)); 
                double terminoAx = Math.Pow(A * X, N - k);
                double terminoBy = Math.Pow(B * Y, k);
                
                double valorTermino = combinacion * terminoAx * terminoBy;
                sum += valorTermino;
                
                Terminos.Add($"Término k={k}: {valorTermino}");
            }
            ResultadoTotal = sum;
        }
        return Page();
    }

    private double Factorial(int num)
    {
        if (num <= 1) return 1;
        double res = 1;
        for (int i = 2; i <= num; i++) res *= i;
        return res;
    }
}