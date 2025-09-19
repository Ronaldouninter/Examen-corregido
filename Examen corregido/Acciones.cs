using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_corregido
{
    internal class Acciones
    {
        private List<double> lista = new List<double>();

        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Matricula { get; set; }

        public Acciones()
        {
            Carrera = "Ingeniería en sistemas";
            Nombre = "Diego";
            Matricula = "113406";
        }

        public Acciones(string carrera, string nombre, string matricula)
        {
            Carrera = carrera;
            Nombre = nombre;
            Matricula = matricula;
        }
        public void Agregar()
        {
            Console.WriteLine("Ingrese la cantidad de números que desea agregar:");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ingrese el número {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double numero))
                {
                    lista.Add(numero);
                }
                else
                {
                    Console.WriteLine("Número inválido.");
                }
            }
        }


        public void Mostrar()
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }
            Console.WriteLine("Valores en la lista:");
            foreach (var valor in lista)
            {
                Console.WriteLine(valor);
            }
        }

        public bool Actualizar(int indice, double nuevoValor)
        {
            if (indice >= 0 && indice < lista.Count)
            {
                lista[indice] = nuevoValor;
                return true;
            }
            return false;
        }

        public bool Eliminar(int indice)
        {
            if (indice >= 0 && indice < lista.Count)
            {
                lista.RemoveAt(indice);
                return true;
            }
            return false;
        }

        public double? Minimo()
        {
            if (lista.Count == 0) return null;
            return lista.Min();
        }

        public double? Maximo()
        {
            if (lista.Count == 0) return null;
            return lista.Max();
        }

        public double? Primero()
        {
            if (lista.Count == 0) return null;
            return lista[0];
        }

        public void OrdenarAsc()
        {
            lista.Sort();
        }

        public void OrdenarDesc()
        {
            lista.Sort();
            lista.Reverse();
        }

        public void Reversa()
        {
            lista.Reverse();
        }

        public double[] ConvertirAAreglo()
        {
            return lista.ToArray();
        }

        public void ExportarExcelSimulado()
        {
            Console.WriteLine("Índice\tValor");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"{i}\t{lista[i]}");
            }
        }
    }
}
