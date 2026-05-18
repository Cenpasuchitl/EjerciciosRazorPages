using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class CifradoModel : PageModel
    {
        //Definir
        [BindProperty]
        public int numeroC { get; set; } = 0;
        [BindProperty]
        public string mensajeC { get; set; } = "";
        [BindProperty]
        public int numeroD { get; set; } = 0;
        [BindProperty]
        public string mensajeD { get; set; } = "";

        public string resultado { get; set; } = "";

        public string abecedario = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public void OnGet()
        {
        }
        public void OnPost()
        {
            if (!string.IsNullOrEmpty(mensajeC) && numeroC != 0)
            {
                int dezaC = numeroC;
                string mensaje = mensajeC.ToUpper();
                resultado = "Mensaje Cifrado: ";
                foreach (char letra in mensaje)
                {
                    int indice = abecedario.IndexOf(letra);
                    if (indice != -1)
                    {
                        int nuevoIndice = (indice + numeroC) % 25;
                        resultado += abecedario[nuevoIndice];
                    }
                    else
                    {
                        resultado += letra;
                    }
                }
            }

            else if (!string.IsNullOrEmpty(mensajeD) && numeroD != 0)
            {
                int dezaD = numeroD;
                string mensaje = mensajeD.ToUpper();
                resultado = "Mensaje Descifrado: ";

                foreach (char letra in mensaje)
                {
                    int indice = abecedario.IndexOf(letra);

                    if (indice != -1)
                    {
                        int nuevoIndice = (indice - dezaD) % 25;
                        if (nuevoIndice < 0) nuevoIndice += 25;

                        resultado += abecedario[nuevoIndice];
                    }
                    else
                    {
                        resultado += letra;
                    }
                }
            }
            ModelState.Clear();
        }
    }
}