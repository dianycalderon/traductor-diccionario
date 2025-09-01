using System;
using System.Collections.Generic;

class Traductor
{
    // Diccionario Inglés -> Español
    static Dictionary<string, string> diccionario = new Dictionary<string, string>()
    {
        {"time", "tiempo"},
        {"person", "persona"},
        {"year", "año"},
        {"way", "camino"},
        {"day", "día"},
        {"thing", "cosa"},
        {"man", "hombre"},
        {"world", "mundo"},
        {"life", "vida"},
        {"hand", "mano"},
        {"part", "parte"},
        {"child", "niño"},
        {"eye", "ojo"},
        {"woman", "mujer"},
        {"place", "lugar"},
        {"work", "trabajo"},
        {"week", "semana"},
        {"case", "caso"},
        {"point", "punto"},
        {"government", "gobierno"},
        {"company", "empresa"}
    };

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("⚠ Opción inválida. Intente nuevamente.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    TraducirFrase();
                    break;
                case 2:
                    AgregarPalabra();
                    break;
                case 0:
                    Console.WriteLine("✅ Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("⚠ Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }

    static void TraducirFrase()
    {
        Console.Write("\nIngrese la frase que desea traducir: ");
        string frase = Console.ReadLine();

        string[] palabras = frase.Split(' ', ',', '.', ';', '!', '?');
        string traduccion = frase;

        foreach (string palabra in palabras)
        {
            if (string.IsNullOrWhiteSpace(palabra)) continue;

            string palabraMinus = palabra.ToLower();
            if (diccionario.ContainsKey(palabraMinus))
            {
                // Reemplaza solo esa palabra exacta en la frase
                traduccion = traduccion.Replace(palabra, diccionario[palabraMinus]);
            }
        }

        Console.WriteLine("\n🔎 Traducción resultante: ");
        Console.WriteLine(traduccion);
    }

    static void AgregarPalabra()
    {
        Console.Write("\nIngrese la palabra en inglés: ");
        string ingles = Console.ReadLine().ToLower();

        Console.Write("Ingrese su traducción al español: ");
        string espanol = Console.ReadLine().ToLower();

        if (!diccionario.ContainsKey(ingles))
        {
            diccionario.Add(ingles, espanol);
            Console.WriteLine($"✅ Palabra agregada: {ingles} -> {espanol}");
        }
        else
        {
            Console.WriteLine("⚠ Esa palabra ya existe en el diccionario.");
        }
    }
}
