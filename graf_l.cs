using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace liste_2026_39b
{
    internal class graf_l
    {
        public string[] cvor;
        public List<grana>[] lista;
        public graf_l() { }
        public void Unos()
        {
            Console.WriteLine("Broj cvorova=");
            int n = Convert.ToInt32(Console.ReadLine());
            cvor = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Cvor " + i + "=");
                cvor[i] = Console.ReadLine();
            }
            lista = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                lista[i] = new List<grana>();
                Console.WriteLine($"Sused cvora {i}");
                int sused = Convert.ToInt32(Console.ReadLine());
                while (sused != -1)
                {
                    Console.WriteLine($"Tezina grane {i} - {sused}");
                    int tezina = Convert.ToInt32(Console.ReadLine());
                    grana nova = new grana();
                    nova.kraj = sused;
                    nova.tezina = tezina;
                    lista[i].Add(nova);
                    Console.WriteLine($"Sused cvora {i}");
                    sused = Convert.ToInt32(Console.ReadLine());
                }
            }
            return;
        }
        public void Ispis()
        {
            for (int i = 0; i < cvor.Length; i++)
            {
                Console.WriteLine("Cvor " + i + "=" + cvor[i]);
                foreach (grana g in lista[i])
                {
                    Console.WriteLine($"Sused {g.kraj} tezina {g.tezina}");
                }
            }
        }
        public void Snimi()
        {
            System.IO.StreamWriter sw = new System.IO.StreamWriter("milos_l.txt");
            sw.WriteLine(cvor.Length);
            for (int i = 0; i < cvor.Length; i++)
            {
                sw.WriteLine(cvor[i]);
                foreach (grana g in lista[i])
                {
                    sw.WriteLine(g.kraj);
                    sw.WriteLine(g.tezina);
                }
                sw.WriteLine(-1);
            }
            sw.Close();
        }
        public void Ucitaj()
        {
            System.IO.StreamReader sr = new System.IO.StreamReader("milos_l.txt");
            int n = Convert.ToInt32(sr.ReadLine());
            cvor = new string[n];
            List<grana>[] lista = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                cvor[i] = sr.ReadLine();
                lista[i] = new List<grana>();
                int sused = Convert.ToInt32(sr.ReadLine());
                while (sused != -1)
                {
                    int tezina = Convert.ToInt32(sr.ReadLine());
                    grana nova = new grana();
                    nova.kraj = sused;
                    nova.tezina = tezina;
                    lista[i].Add(nova);
                    sused = Convert.ToInt32(sr.ReadLine());
                }
            }
            sr.Close();
        }
        public int povezan()
        {
            return 0;
        }
        public string BF(int poc)
        {
            string rez = "";
            int[] T = new int[cvor.Length];
            for (int i = 0; i < cvor.Length; i++)
            {
                T[i] = 99;
            }
            T[poc] = 0;
            List<grana_t> grane_t = new List<grana_t>();
            for (int i = 0; i < cvor.Length; i++)
            {
                foreach (grana g in lista[i])
                {
                    grana_t nova = new grana_t();
                    nova.Od = i;
                    nova.Do = g.kraj;
                    nova.W = g.tezina;
                    grane_t.Add(nova);
                }
            }
                int iter = 0;
                while (iter < cvor.Length)
                {
                    int bilo = 0;
                    for (int i = 0; i< grane_t.Count; i++)
                    {
                        if (T[grane_t[i].Od] + grane_t[i].W < T[grane_t[i].Do])
                        {
                            T[grane_t[i].Do] = T[grane_t[i].Od] + grane_t[i].W;
                            bilo = 1;
                        }
                    }
                    if (bilo == 0) break;
                    iter++;
                }
                if (iter == cvor.Length)
                {
                    rez = "Postoji negativan ciklus"+iter.ToString();
                }
                else
                {
                    for (int i = 0; i < cvor.Length; i++)
                    {
                        rez += $"Cvor {i} = {cvor[i]} Tezina={T[i]}\n";
                }
            }
            return rez;
        }
    }
}
  


    
    

