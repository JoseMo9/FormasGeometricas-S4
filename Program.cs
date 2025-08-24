using System;
using System.Collections.Generic;

namespace FormasGeometricas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Instancias de clases derivadas
            var circulo = new Circulo(5.0);          // Radio = 5
            var rectangulo = new Rectangulo(4.0, 6.0); // Ancho = 4, Alto = 6

            // 2) Lista de la clase base (polimorfismo)
            List<Forma> formas = new List<Forma> { circulo, rectangulo };

            // 3) Recorrer y llamar al mismo método (se comporta distinto según el tipo real)
            Console.WriteLine("=== ÁREAS DE LAS FORMAS ===");
            foreach (var forma in formas)
            {
                Console.WriteLine($"{forma.Nombre}: Área = {forma.CalcularArea():F2}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
