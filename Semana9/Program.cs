using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca;
namespace Semana9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangulo t = new Triangulo();
            Cuadrado c = new Cuadrado();
            int opc1, opc2;
            string conti;

            do
            {
                menu1();
                do
                {
                    Console.WriteLine("Ingrese una opcion: ");
                    opc1 = int.Parse(Console.ReadLine());

                    if (opc1 < 0 | opc1 > 4)
                        Console.WriteLine("Error. Try Again...");
                    else break;

                } while (true);

                switch (opc1)
                {
                    case 0: return;
                    case 1:

                        opc2 = menu2();

                        switch (opc2)
                        {
                            case 1:t.area(); break;
                            case 2:t.perimetro(); break;
                            default: Console.WriteLine("\nOpcion no valida. "); break;
                        }

                        break;
                    case 2: 
                        opc2 = menu2();
                        Console.Write("\n Ingrese lado :");
                        int l = int.Parse(Console.ReadLine());
                        switch (opc2)
                        {
                            case 1: c.area(l); break;
                            case 2: c.perimetro(l); break;
                            default: Console.WriteLine("\nOpcion no valida. "); break;
                        }break;
                    case 3: break;
                    case 4: break;
                }


                do 
                {
                    Console.Write("¿Desea continuar? (s/n): ");
                    conti = Console.ReadLine();
                    if (conti != "s" & conti != "n")
                        Console.WriteLine("Error. Ingrese nuevamente 's' o 'n'");
                    else break;

                }while (true);


            } while (conti == "s");
        }
        static void menu1()
        {
            Console.WriteLine("BIENVENIDOS ALAREA DE AREAS Y PERIMETROS\n");
            Console.WriteLine("*     1. Triangulo        *");
            Console.WriteLine("*     1. Rectangulo       *");
            Console.WriteLine("*     3. Cuadrado         *");
            Console.WriteLine("*     4. Trapecio         *");
            Console.WriteLine("*     0. Salir            *");
        }
        static int menu2()
        {
            Console.WriteLine("\n*** Seleccione calculo ***");
            Console.WriteLine("*        1. Area         *");
            Console.WriteLine("*        2. Perimetro    *");
            Console.WriteLine("************************\n");

            Console.WriteLine("Ingrese opcion: ");
            int opc = int.Parse(Console.ReadLine());
            return opc;

        }
    }
}