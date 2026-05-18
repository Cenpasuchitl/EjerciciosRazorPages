using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class IMCModel : PageModel
    {
        //Definir
        [BindProperty]
        public string peso { get; set; } = "";
        [BindProperty]
        public string altura { get; set; } = "";
        public Decimal imc = 0;
        public string resultado = "";
        public void OnGet()
        {
        }
        public void OnPost()
        {
            Decimal pes = Convert.ToDecimal(peso);
            Decimal alt = Convert.ToDecimal(altura);
            imc = pes/(alt*alt);
            switch (imc)
            {
                case < 18:
                    resultado = "Bajo peso";
                    break;
                case >= 18 and < 25:
                    resultado = "Peso normal";
                    break;
                case >= 25 and < 27:
                    resultado = "Sobrepeso";
                    break;
                case >= 27 and < 30:
                    resultado = "Obesidad grado 1";
                    break;
                case >= 30 and < 40:
                    resultado = "Obesidad grado 2";
                    break;
                default:
                    resultado = "Obesidad grado 3";
                    break;
            }

            ModelState.Clear();
        }
    }
}