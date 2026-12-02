using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace liste_2026_39b
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n=99;
            graf_l novi=null;

            while (n!=0)
            {
                Console.WriteLine("Odaberite:");
                Console.WriteLine("1: Unos");
                Console.WriteLine("2: Snimi");
                Console.WriteLine("3: Ucitaj");
                Console.WriteLine("4: Ispis");
                Console.WriteLine("5: L-M");
                Console.WriteLine("6: M-L");
                Console.WriteLine("7: Usmeren");
                Console.WriteLine("8: Povezan");
                Console.WriteLine("9: Dajkstra");
                Console.WriteLine("10: BF");
                Console.WriteLine("11: Kruskal");
                Console.WriteLine("0: Kraj");
                n = Convert.ToInt32(Console.ReadLine());
                switch (n)
                {
                    case 0:
                        Console.WriteLine("Kraj");
                        break;
                    case 1:
                        novi = new graf_l();
                        novi.Unos();
                        break;
                    case 2:
                        if (novi != null) { 
                          novi.Snimi();
                        }
                        break;
                    case 3:
                        novi = new graf_l();
                        novi.Ucitaj();
                        break;
                    case 4:
                        if (novi != null)
                        {
                            novi.Ispis();
                        }
                        break;
                    case 7:
                        if (novi != null)
                        {
                            if (graf_m.neusmeren(novi))
                            {
                                Console.WriteLine("Graf nije usmeren");
                            }
                            else
                            {
                                Console.WriteLine("Graf je usmeren");
                            }
                        }
                        break;
                    case 10:
                        if (novi != null)
                        {
                            Console.WriteLine("Koji je pocetni cvor?");
                            int poc = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine(novi.BF(poc));
                        }
                        break;
                        case 11:
                            if (novi != null)
                            {
                                Console.WriteLine(novi.Kruskal());
                            }
                            break;
                    default:
                        break;
                }
                if (n == 0)
                {
                    break;
                }
            }
        }
    }
}
