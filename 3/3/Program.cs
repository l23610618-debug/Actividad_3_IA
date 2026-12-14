using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static double Grado(double x, double inicio, double fin)
        {
            double g = (x - inicio) / (fin - inicio);
            return Math.Max(0, Math.Min(1, g));
        }
        static void Main(string[] args)
        {
            Console.Write("Temperatura (°C): ");
            double t = double.Parse(Console.ReadLine());
            Console.Write("Humedad (%): ");
            double h = double.Parse(Console.ReadLine());

            // 1. Convertir los números en grados
            double fria = Grado(t, 23, 15);
            double templada = Math.Min(Grado(t, 18, 25), Grado(t, 32, 25));
            double caliente = Grado(t, 27, 35);
            double seca = Grado(h, 60, 30);
            double humeda = Grado(h, 40, 70);

            // 2. Reglas
            double r1 = fria;                        // velocidad 10
            double r2 = Math.Min(templada, seca);    // velocidad 40
            double r3 = Math.Min(templada, humeda);  // velocidad 60
            double r4 = Math.Min(caliente, seca);    // velocidad 80
            double r5 = Math.Min(caliente, humeda);  // velocidad 100

            // 3. Resultado: promedio de las reglas activas
            double velocidad = (r1 * 10 + r2 * 40 + r3 * 60 + r4 * 80 + r5 * 100)
                               / (r1 + r2 + r3 + r4 + r5);

            Console.WriteLine("Velocidad del ventilador: {0:F1} %", velocidad);
            Console.ReadKey();
        }
    }
}
