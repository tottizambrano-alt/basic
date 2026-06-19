using System;

namespace EjerciciosBasicos
{
    class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=============================================");
                Console.WriteLine("          MENÚ DE EJERCICIOS EN C#           ");
                Console.WriteLine("=============================================");
                Console.WriteLine("1. Suma de dos números");
                Console.WriteLine("2. Número positivo, negativo o cero");
                Console.WriteLine("3. Tabla de multiplicar (For)");
                Console.WriteLine("4. Adivina el número (While)");
                Console.WriteLine("5. Calcular el área de un rectángulo (Función)");
                Console.WriteLine("6. Salir");
                Console.WriteLine("=============================================");
                Console.Write("Selecciona una opción (1-6): ");

                string opcion = Console.ReadLine();
                Console.WriteLine(); // Espacio en blanco

                switch (opcion)
                {
                    case "1":
                        EjecutarSuma();
                        break;
                    case "2":
                        EjecutarCondicional();
                        break;
                    case "3":
                        EjecutarTablaMultiplicar();
                        break;
                    case "4":
                        EjecutarAdivinaNumero();
                        break;
                    case "5":
                        EjecutarAreaRectangulo();
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("¡Gracias por usar el programa! Presiona cualquier tecla para cerrar.");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }

        // =======================================================
        // 1. PROBLEMA BÁSICO: Suma de dos números
        // =======================================================
        static void EjecutarSuma()
        {
            Console.WriteLine("--- EJERCICIO 1: SUMA DE DOS NÚMEROS ---");
            Console.Write("Introduce el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Introduce el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double suma = num1 + num2;
            Console.WriteLine($"\nResultado: La suma de {num1} y {num2} es: {suma}");
        }

        // =======================================================
        // 2. PROBLEMA CON CONDICIONAL: Positivo, negativo o cero
        // =======================================================
        static void EjecutarCondicional()
        {
            Console.WriteLine("--- EJERCICIO 2: CONDICIONAL ---");
            Console.Write("Introduce un número: ");
            double numero = Convert.ToDouble(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine("Resultado: El número es Positivo.");
            }
            else if (numero < 0)
            {
                Console.WriteLine("Resultado: El número es Negativo.");
            }
            else
            {
                Console.WriteLine("Resultado: El número es igual a cero.");
            }
        }

        // =======================================================
        // 3. PROBLEMA CON BUCLE FOR: Tabla de multiplicar
        // =======================================================
        static void EjecutarTablaMultiplicar()
        {
            Console.WriteLine("--- EJERCICIO 3: TABLA DE MULTIPLICAR ---");
            Console.Write("¿De qué número quieres la tabla de multiplicar?: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"\n--- Tabla del {numero} ---");
            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }
        }

        // =======================================================
        // 4. PROBLEMA CON BUCLE WHILE: Adivina el número
        // =======================================================
        static void EjecutarAdivinaNumero()
        {
            Console.WriteLine("--- EJERCICIO 4: ADIVINA EL NÚMERO ---");
            int numeroSecreto = 7; // El número que el usuario debe adivinar
            int intento = 0;

            Console.WriteLine("¡He guardado un número secreto! Intenta adivinar cuál es.");

            while (intento != numeroSecreto)
            {
                Console.Write("Introduce tu número: ");
                intento = Convert.ToInt32(Console.ReadLine());

                if (intento != numeroSecreto)
                {
                    Console.WriteLine("Incorrecto. ¡Sigue intentando!");
                }
            }

            Console.WriteLine("\n¡Correcto! Has adivinado el número.");
        }

        // =======================================================
        // 5. PROBLEMA CON FUNCIONES: Área de un rectángulo
        // =======================================================

        // Esta es la función encargada de calcular el área (A = b * h)
        static double CalcularArea(double baseRectangulo, double alturaRectangulo)
        {
            return baseRectangulo * alturaRectangulo;
        }

        static void EjecutarAreaRectangulo()
        {
            Console.WriteLine("--- EJERCICIO 5: ÁREA DE UN RECTÁNGULO ---");

            // Pedir los datos al usuario
            Console.Write("Introduce la base del rectángulo: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Introduce la altura del rectángulo: ");
            double h = Convert.ToDouble(Console.ReadLine());

            // Llamar a la función pasándole los datos
            double area = CalcularArea(b, h);

            // Mostrar el resultado
            Console.WriteLine($"\nEl área calculada para el rectángulo es: {area}");
        }
    }
}