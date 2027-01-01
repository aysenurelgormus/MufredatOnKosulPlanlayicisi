using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MufredatOnKosulPlanlayicisi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;   
            string[] satirlar = File.ReadAllLines("dersler.txt", Encoding.UTF8);
        
            var graf = new Dictionary<string, List<string>>();

            foreach (string satir in satirlar)
            {
                if (satir.Trim() == "") continue;
                string ders = satir.Split(':')[0].Trim();
                graf.Add(ders, new List<string>());
            }

            foreach (string satir in satirlar)
            {
                if (satir.Trim() == "") continue;
                string[] parcalar = satir.Split(':');
                string ders = parcalar[0].Trim();

                foreach (string parca in parcalar[1].Split(','))
                {
                    string onKosul = parca.Trim();
                    if (onKosul == "") continue;
                    graf[onKosul].Add(ders);   
                }
            }
            
            foreach (var cift in graf)
            {
                Console.WriteLine(cift.Key + " -> " + string.Join(", ", cift.Value));
            }

            Console.ReadLine();
        }
    }
}