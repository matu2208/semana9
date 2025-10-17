using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Triangulo
    {
        public void area()
        {
            Console.WriteLine("Ingrese base: ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura: ");
            int h = int.Parse(Console.ReadLine());
            Console.WriteLine("\nArea: + (b * h / 2");
        }
        public void perimetro()
        {
            Console.WriteLine("\n Ingrese el lado1 :");
            int L1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el lado2: ");
            int L2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese lado3: ");
            int L3 = int.Parse(Console.ReadLine());
            Console.WriteLine("\nPerimetro: " + (L1 + L2 + L3));
        }
    }
}
