using System;
using System.Collections.Generic;

namespace RegistroPersonas
{
    class Program
    {
        static void Main(string[] args)
        {
            int numpersonas = SolicitarNumeroPersonas();
            List<(string Nombre, int Edad)> personas = RegistrarPersonas(numpersonas);
            MostrarResultados(personas);
            Console.ReadKey();
        }

        static int SolicitarNumeroPersonas()
        {
            int numpersonas;
            while (true)
            {
                Console.Write("Ingrese el numero de personas a registrar: ");
                if (int.TryParse(Console.ReadLine(), out numpersonas) && numpersonas >= 1)
                    return numpersonas;

                Console.WriteLine("Error: Cantidad inválida porfavor intente nuevamente.");
            }
        }

        static List<(string Nombre, int Edad)> RegistrarPersonas(int numpersonas)
        {
            List<(string Nombre, int Edad)> personas = new List<(string, int)>();

            for (int i = 0; i < numpersonas; i++)
            {
                Console.WriteLine($"\nPersona {i + 1}");
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                int edad;
                while (true)
                {
                    Console.Write("Edad: ");
                    if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)
                        break;

                    Console.WriteLine("Error: Edad inválida porfavor intente nuevamente.");
                }

                personas.Add((nombre, edad));
            }

            return personas;
        }

        static bool EsMayorDeEdad(int edad)
        {
            return edad >= 18;
        }

        static void MostrarResultados(List<(string Nombre, int Edad)> personas)
        {
            if (personas.Count == 1)
            {
                var persona = personas[0];
                Console.WriteLine("\nResultado:");
                if (EsMayorDeEdad(persona.Edad))
                    Console.WriteLine($"{persona.Nombre} tiene {persona.Edad} años y es mayor de edad.");
                else
                    Console.WriteLine($"{persona.Nombre} tiene {persona.Edad} años y es menor de edad.");
            }
            else
            {
                Console.WriteLine("\nLista general:");
                foreach (var persona in personas)
                    Console.WriteLine($"{persona.Nombre} - {persona.Edad} años");

                Console.WriteLine("\nMayores de edad:");
                foreach (var persona in personas)
                    if (EsMayorDeEdad(persona.Edad))
                        Console.WriteLine($"{persona.Nombre} - {persona.Edad} años");

                Console.WriteLine("\nMenores de edad:");
                foreach (var persona in personas)
                    if (!EsMayorDeEdad(persona.Edad))
                        Console.WriteLine($"{persona.Nombre} - {persona.Edad} años");
            }
        }
    }
}