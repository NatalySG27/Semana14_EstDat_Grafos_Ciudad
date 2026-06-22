using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        //1. Lista de vertices
        //2. Matriz de adyacencia
        //3. Crear grafo
        //4. Recorrer grafo

        ListaSimple l_Vert = new ListaSimple();
        int[,] ma;

        public Grafo(int cant)
        {
            for (int i = 0; i < cant; i++)
            {
                Ciudad c = new Ciudad();
                Console.Write("Ingrese nombre de la ciudad: ");
                c.nomb = Console.ReadLine();
                Console.Write("Tipo de Clima: ");
                c.tipo_clima = Console.ReadLine();
                Console.Write("Temperatura: ");
                c.temper = float.Parse(Console.ReadLine());

                l_Vert.Insertar(c);
            }
            ma = new int[cant, cant];
        }

        public Vertice GetInicio()
        {
            return l_Vert.primero;
        }

        //matrices
        public void GenerarMatriz()
        {
            Random r = new Random();
            for (int i = 0;i < ma.GetLength(0);i++)
            {
                for (int j = 0;j < ma.GetLength(1);j++)
                {
                    ma[i, j] = r.Next(0, 2);
                }
            }
        }

        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        public void CrearGrafo()
        {
            Vertice temp_i = l_Vert.primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_Vert.primero;
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    //i, j
                    //temp_i, temp_j
                    if (ma[i, j] == 1)
                    {
                        //unir temp_i con el temp_j
                        if (temp_i.arista1 == null) temp_i.arista1 = temp_j;
                        else if (temp_i.arista2 == null) temp_i.arista2 = temp_j;
                        else if (temp_i.arista3 == null) temp_i.arista3 = temp_j;
                        else if (temp_i.arista4 == null) temp_i.arista4 = temp_j;
                        else if (temp_i.arista5 == null) temp_i.arista5 = temp_j;
                    }
                    temp_j = temp_j.sig;
                }
                temp_i = temp_i.sig;
            }
        }

        public void Recorrer(Vertice v)
        {
            Console.WriteLine("----------------------------------------");
            Console.Write("Ciudad actual: \n" + v.dato);
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Viajes disponibles: ");
            if (v.arista1 != null) Console.WriteLine("1. " + v.arista1.dato);
            if (v.arista2 != null) Console.WriteLine("2. " + v.arista2.dato);
            if (v.arista3 != null) Console.WriteLine("3. " + v.arista3.dato);
            if (v.arista4 != null) Console.WriteLine("4. " + v.arista4.dato);
            if (v.arista5 != null) Console.WriteLine("5. " + v.arista5.dato);
            Console.Write("Ingrese una alternativa: ");
            int op = int.Parse(Console.ReadLine());

            switch(op)
            {
                case 1:
                    Recorrer(v.arista1);
                    break;
                case 2:
                    Recorrer(v.arista2);
                    break;
                case 3:
                    Recorrer(v.arista3);
                    break;
                case 4:
                    Recorrer(v.arista4);
                    break;
                case 5:
                    Recorrer(v.arista5);
                    break;
                default:
                    break;
            }
        }
    }
}
