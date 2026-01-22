using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace PruebaTecnica_MatiasSposaro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("    PRUEBA TÉCNICA - ASINCE MSL GROUP");
            Console.WriteLine("         Matías Sposaro");
            Console.WriteLine("═══════════════════════════════════════\n");

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        EjecutarPregunta1();
                        break;
                    case "2":
                        Console.Clear();
                        EjecutarPregunta2();
                        break;
                    case "3":
                        Console.Clear();
                        EjecutarPregunta3();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("\n¡Gracias por revisar la prueba técnica!");
                        break;
                    default:
                        Console.WriteLine("\nOpción inválida!! Intente nuevamente.\n");
                        break;
                }

                if (continuar && opcion != "0")
                {
                    Console.WriteLine("\n\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        //Función para mostrar el menú
        static void MostrarMenu()
        {
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("1. Pregunta #1 ");
            Console.WriteLine("2. Pregunta #2 ");
            Console.WriteLine("3. Pregunta #3 ");
            Console.WriteLine("0. Salir");
            Console.WriteLine("═══════════════════════════════════════");
            Console.Write("Opción: ");
        }

        //Funciones para ejecutar cada pregunta
        static void EjecutarPregunta1()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("PREGUNTA #1");
            Console.WriteLine("========================================\n");

            Console.WriteLine("Enunciado:");
            Console.WriteLine("Crear una función que reciba int, string y object.");
            Console.WriteLine("Si object es número -> sumarlo al int");
            Console.WriteLine("Si object es string -> concatenarlo al string");
            Console.WriteLine("Si no -> tirar excepción\n");

            ValidarObject(10, "Hola", 5);

            ValidarObject(1, "Hola", "Chau");

            ValidarObject(15, "Texto", 3.5);

        }

        static void EjecutarPregunta2()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("PREGUNTA #2");
            Console.WriteLine("========================================\n");

            Console.WriteLine("Enunciado:");
            Console.WriteLine("Crear una función que reciba un Dictionary<int, string>");
            Console.WriteLine("y separe los valores en dos listas: pares e impares.\n");

            Console.WriteLine("Dictionary de prueba:");

            Dictionary<int, string> datos = new Dictionary<int, string>()
            {
                {1, "Manzana"},
                {2, "Banana"},
                {3, "Cereza"},
                {4, "Dátil"},
                {5, "Elderberry"},
                {6, "Higo"}
            };
                    
            //Dicionario a separar
            foreach (var elemento in datos)
            {
                Console.WriteLine($"  {elemento.Key} -> {elemento.Value}");
            }

            Console.WriteLine("\nResultados:\n");

            DividirEnParesImpares(datos);

        }

        static void EjecutarPregunta3()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("PREGUNTA #3 - SQL");
            Console.WriteLine("========================================\n");

            Console.WriteLine("Enunciado:");
            Console.WriteLine("Dos tablas en SQL:");
            Console.WriteLine("  - Producto: [ID, DESCRIPCION, CODIGO]");
            Console.WriteLine("  - Descuento: [ID, ID_PRODUCTO, FECHA_INICIO, FECHA_FIN, PORCENTAJE]\n");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Query 1: Productos con descuento > 60%");
            Console.WriteLine("----------------------------------------");

            string query1 = @"SELECT Producto.CODIGO, Producto.DESCRIPCION  FROM Producto  INNER JOIN Descuento ON Descuento.ID_PRODUCTO = Producto.ID WHERE Descuento.PORCENTAJE > 60;";
            Console.WriteLine(query1);

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Query 2: Productos con descuento entre Enero y Marzo 2021");
            Console.WriteLine("----------------------------------------");
            string query2 = @"SELECT Producto.CODIGO, Producto.DESCRIPCION,Descuento.PORCENTAJE,Descuento.FECHA_INICIO, Descuento.FECHA_FIN FROM Producto 
                              INNER JOIN Descuento ON Descuento.ID_PRODUCTO = Producto.ID 
                              WHERE Descuento.FECHA_INICIO >= '2021-01-01' AND Descuento.FECHA_INICIO <= '2021-03-01';";
            Console.WriteLine(query2);

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Query 3: Productos con códigos específicos (ADF32, POP79, LLE51)");
            Console.WriteLine("----------------------------------------");
            string query3 = @"SELECT Producto.CODIGO, Producto.DESCRIPCION, Descuento.PORCENTAJE, Descuento.FECHA_INICIO, Descuento.FECHA_FIN FROM Producto 
                             INNER JOIN Descuento ON Producto.ID = Descuento.ID_PRODUCTO 
                              WHERE Producto.CODIGO IN ('ADF32', 'POP79', 'LLE51');";
            Console.WriteLine(query3);
        }


        //Función para dividir el diccionario en listas de pares e impares
        static void DividirEnParesImpares(Dictionary<int, string> diccionario)
        {
            List<string> valoresPares = new List<string>();

            List<string> valoresImpares = new List<string>();

            foreach (var elemento in diccionario)
            {
                if (elemento.Key % 2 == 0)
                {
                    valoresPares.Add(elemento.Value);
                }
                else
                {
                    valoresImpares.Add(elemento.Value);
                }
            }
            Console.WriteLine("Lista de valores con llaves pares:");
            foreach (var valor in valoresPares)
            {
                Console.WriteLine("  - " + valor);
            }
            Console.WriteLine("\nLista de valores con llaves impares:");
            foreach (var valor in valoresImpares)
            {
                Console.WriteLine("  - " + valor);
            }
        }

        static void ValidarObject(int numero, string texto, object objeto)
        {
            try
            {
                if (objeto is int)
                {
                    int numeroConvertido = (int)objeto;
                    int resultadoSuma = numero + numeroConvertido;
                    Console.WriteLine("El resultado de la suma es: " + resultadoSuma);
                }
                else if (objeto is double)
                {
                    double numeroDecimal = (double)objeto;
                    double resultadoSuma = numero + numeroDecimal;
                    Console.WriteLine("El resultado de la suma es: " + resultadoSuma);
                }
                else if (objeto is string)
                {
                    string textoConvertido = (string)objeto;
                    string resultadoConcatenacion = texto + " " + textoConvertido;
                    Console.WriteLine("El resultado de la concatenación es: " + resultadoConcatenacion);
                }
                else
                {
                    throw new ArgumentException("Error: El objeto no es un tipo válido (int, double o string).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}