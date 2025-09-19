using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_corregido
{
    public enum MenuOpcion
    {
      
        AgregarNumero = 1,
        MostrarLista  ,
        ActualizarPorIndice ,
        EliminarPorIndice ,
        MostrarMinimo ,
        MostrarMaximo ,
        MostrarPrimero ,
        OrdenarAscendente ,
        OrdenarDescendente ,
        InvertirLista ,
        ConvertirAArregloYMostrar ,
        ExportarExcelSimulado ,
        Salir ,

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var acciones = new Acciones("Ronaldo Nuñez ", "Ingeniería en Sistemas","113406");
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- Menú ---");
                foreach (MenuOpcion opcion in Enum.GetValues(typeof(MenuOpcion)))
                {
                    Console.WriteLine($"{(int)opcion}. {opcion}");
                }
                Console.Write("Seleccione una opción: ");
                string entrada = Console.ReadLine();
                int seleccion;
                if (!int.TryParse(entrada, out seleccion) || !Enum.IsDefined(typeof(MenuOpcion), seleccion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch ((MenuOpcion)seleccion)
                {
                    case MenuOpcion.Salir:
                        continuar = false;
                        break;

                    case MenuOpcion.AgregarNumero:
                        Console.Write("¿Cuántos números desea agregar? ");
                        string cantidadStr = Console.ReadLine();
                        int cantidad;
                        if (int.TryParse(cantidadStr, out cantidad) && cantidad > 0)
                        {
                            for (int i = 1; i <= cantidad; i++)
                            {
                                Console.Write($"Ingrese el número #{i}: ");
                                string valorStr = Console.ReadLine();
                                double valor;
                                if (double.TryParse(valorStr.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valor))
                                {
                                    acciones.Agregar();
                                    Console.WriteLine("Número agregado.");
                                }
                                else
                                {
                                    Console.WriteLine("Valor inválido. Intente nuevamente.");
                                    i--; // Repetir el mismo número
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Cantidad inválida.");
                        }
                        break;

                    case MenuOpcion.MostrarLista:
                        acciones.Mostrar();
                        break;

                    case MenuOpcion.ActualizarPorIndice:
                        Console.Write("Ingrese el índice a actualizar: ");
                        string indiceStr = Console.ReadLine();
                        int indice;
                        if (int.TryParse(indiceStr, out indice))
                        {
                            Console.Write("Ingrese el nuevo valor: ");
                            string nuevoValorStr = Console.ReadLine();
                            double nuevoValor;
                            if (double.TryParse(nuevoValorStr, out nuevoValor))
                            {
                                if (acciones.Actualizar(indice, nuevoValor))
                                    Console.WriteLine("Valor actualizado.");
                                else
                                    Console.WriteLine("Índice fuera de rango.");
                            }
                            else
                            {
                                Console.WriteLine("Valor inválido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;

                    case MenuOpcion.EliminarPorIndice:
                        Console.Write("Ingrese el índice a eliminar: ");
                        string eliminarStr = Console.ReadLine();
                        int eliminarIndice;
                        if (int.TryParse(eliminarStr, out eliminarIndice))
                        {
                            if (acciones.Eliminar(eliminarIndice))
                                Console.WriteLine("Valor eliminado.");
                            else
                                Console.WriteLine("Índice fuera de rango.");
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;

                    case MenuOpcion.MostrarMinimo:
                        var min = acciones.Minimo();
                        Console.WriteLine(min.HasValue ? $"Mínimo: {min.Value}" : "La lista está vacía.");
                        break;

                    case MenuOpcion.MostrarMaximo:
                        var max = acciones.Maximo();
                        Console.WriteLine(max.HasValue ? $"Máximo: {max.Value}" : "La lista está vacía.");
                        break;

                    case MenuOpcion.MostrarPrimero:
                        var primero = acciones.Primero();
                        Console.WriteLine(primero.HasValue ? $"Primero: {primero.Value}" : "La lista está vacía.");
                        break;

                    case MenuOpcion.OrdenarAscendente:
                        acciones.OrdenarAsc();
                        Console.WriteLine("Lista ordenada ascendentemente.");
                        break;

                    case MenuOpcion.OrdenarDescendente:
                        acciones.OrdenarDesc();
                        Console.WriteLine("Lista ordenada descendentemente.");
                        break;

                    case MenuOpcion.InvertirLista:
                        acciones.Reversa();
                        Console.WriteLine("Lista invertida.");
                        break;

                    case MenuOpcion.ConvertirAArregloYMostrar:
                        var arreglo = acciones.ConvertirAAreglo();
                        Console.WriteLine("Arreglo:");
                        foreach (var num in arreglo)
                        {
                            Console.WriteLine(num);
                        }
                        break;

                    case MenuOpcion.ExportarExcelSimulado:
                        acciones.ExportarExcelSimulado();
                        break;
                }
            }
            Console.WriteLine("Programa finalizado.");
        }
    }
}
