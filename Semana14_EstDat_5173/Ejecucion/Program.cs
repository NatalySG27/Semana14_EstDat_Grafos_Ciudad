using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo gr = new Grafo(4);
            gr.GenerarMatriz();
            gr.MostrarMatriz();
            Console.ReadKey();
            gr.CrearGrafo();
            gr.Recorrer(gr.GetInicio());
        }
    }
}
