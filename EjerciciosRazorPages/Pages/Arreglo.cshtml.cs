using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;


namespace EjerciciosRazorPages.Pages
{
    public class ArregloModel : PageModel
    {
        public int[] Numeros { get; set; } = new int[20];
        public int[] NumerosOrdenados { get; set; } = new int[20];
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public double Mediana { get; set; }
        public string Moda { get; set; } = "";
        public bool Procesado { get; set; } = false;

        public void OnGet()
        {
        }
        public void OnPost()
        {
            Random rand = new Random();
            for (int i = 0; i < Numeros.Length; i++)
            {
                Numeros[i] = rand.Next(0, 101);
            }
            Suma = Numeros.Sum();
            Promedio = Numeros.Average();
            NumerosOrdenados = (int[])Numeros.Clone();
            Array.Sort(NumerosOrdenados);
            Mediana = (NumerosOrdenados[9] + NumerosOrdenados[10]) / 2.0;
            var grupos = Numeros.GroupBy(n => n).Select(g => new { Numero = g.Key, Repeticiones = g.Count() }).ToList();
            int maxRepeticiones = grupos.Max(g => g.Repeticiones);
            if (maxRepeticiones > 1)
            {
                var valoresModa = grupos.Where(g => g.Repeticiones == maxRepeticiones).Select(g => g.Numero).OrderBy(n => n);
                Moda = string.Join(" y ", valoresModa);
            }
            else
            {
                Moda = "No hay números repetidos (Todos aparecen una sola vez)";
            }
            Procesado = true;
        }
    }
}
