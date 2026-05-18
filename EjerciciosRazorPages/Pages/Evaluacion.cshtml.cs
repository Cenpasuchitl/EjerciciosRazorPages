using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace EjerciciosRazorPages.Pages
{
    public class EvaluacionModel : PageModel
    {
        [BindProperty]
        public double a { get; set; }
        [BindProperty]
        public double b { get; set; }
        [BindProperty]
        public double x { get; set; }
        [BindProperty]
        public double y { get; set; }
        [BindProperty]
        public int n { get; set; }

        public double ResultadoDirecto { get; set; }
        public double ResultadoSumatoria { get; set; }
        public bool CumpleIgualdad { get; set; }
        public bool Procesado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            if (n < 0) return;
            ResultadoDirecto = Math.Pow((a * x) + (b * y), n);
            ResultadoSumatoria = 0;
            double ax = a * x;
            double by = b * y;

            for (int k = 0; k <= n; k++)
            {
                double combinacion = CalcularCombinacion(n, k);
                ResultadoSumatoria += combinacion * Math.Pow(ax, n - k) * Math.Pow(by, k);
            }
            CumpleIgualdad = Math.Abs(ResultadoDirecto - ResultadoSumatoria) < 0.0001;
            Procesado = true;

            ModelState.Clear();
        }
        private double CalcularFactorial(int numero)
        {
            if (numero <= 1) return 1;
            double resultado = 1;
            for (int i = 2; i <= numero; i++) resultado *= i;
            return resultado;
        }
        private double CalcularCombinacion(int n, int k)
        {
            return CalcularFactorial(n) / (CalcularFactorial(k) * CalcularFactorial(n - k));
        }
    }
}