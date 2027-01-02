using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace MufredatOnKosulPlanlayisi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("1- Ders planı   2- Testler   3- Ölçüm");
            string secim = Console.ReadLine();

            if (secim == "1") Plan();
            else if (secim == "2") Testler();
            else if (secim == "3") Olcum();

            Console.ReadLine();
        }

        static void Plan()
        {
            string[] satirlar = File.ReadAllLines("dersler.txt", Encoding.UTF8);
            Array.Reverse(satirlar);
            var graf = Oku(satirlar);
            var sira = Sirala(graf);

            if (sira == null)
            {
                Console.WriteLine("HATA: Müfredatta döngü var!");
                return;
            }

            for (int i = 0; i < sira.Count; i++)
                Console.WriteLine((i + 1) + ". " + sira[i]);

            Console.WriteLine(Dogrula(graf, sira) ? "Sıra doğrulandı." : "Sıra HATALI!");
        }

        // Satırları grafa çevirir (ders -> ondan sonra alınabilecekler)
        static Dictionary<string, List<string>> Oku(string[] satirlar)
        {
            var graf = new Dictionary<string, List<string>>();

            foreach (string satir in satirlar)
            {
                if (satir.Trim() == "") continue;
                if (!satir.Contains(":")) throw new Exception("':' eksik: " + satir);
                graf.Add(satir.Split(':')[0].Trim(), new List<string>());
            }

            foreach (string satir in satirlar)
            {
                if (satir.Trim() == "") continue;
                string[] parcalar = satir.Split(':');

                foreach (string parca in parcalar[1].Split(','))
                {
                    string onKosul = parca.Trim();
                    if (onKosul == "") continue;
                    graf[onKosul].Add(parcalar[0].Trim());
                }
            }
            return graf;
        }

        // Döngü varsa null döndürür
        static List<string> Sirala(Dictionary<string, List<string>> graf)
        {
            // 0 = bakılmadı, 1 = inceleniyor, 2 = bitti
            var durum = new Dictionary<string, int>();
            foreach (string ders in graf.Keys) durum[ders] = 0;

            var sira = new List<string>();

            foreach (string ders in graf.Keys)
                if (durum[ders] == 0 && !Dfs(ders, graf, durum, sira)) return null;

            sira.Reverse();
            return sira;
        }

        static bool Dfs(string ders, Dictionary<string, List<string>> graf,
                        Dictionary<string, int> durum, List<string> sira)
        {
            durum[ders] = 1;

            foreach (string sonraki in graf[ders])
            {
                if (durum[sonraki] == 1) return false;
                if (durum[sonraki] == 0 && !Dfs(sonraki, graf, durum, sira)) return false;
            }

            durum[ders] = 2;
            sira.Add(ders);
            return true;
        }

        static bool Dogrula(Dictionary<string, List<string>> graf, List<string> sira)
        {
            if (sira.Count != graf.Count) return false;

            var yer = new Dictionary<string, int>();
            for (int i = 0; i < sira.Count; i++) yer[sira[i]] = i;

            foreach (var cift in graf)
                foreach (string sonraki in cift.Value)
                    if (yer[cift.Key] > yer[sonraki]) return false;

            return true;
        }

        // ---------- TESTLER ----------
        static void Testler()
        {
            Test("T01 Normal zincir", "SIRALANDI", "A:", "B: A", "C: B");
            Test("T02 Tek ders", "SIRALANDI", "A:");
            Test("T03 Boş girdi", "SIRALANDI");
            Test("T04 İki ön koşul", "SIRALANDI", "A:", "B:", "C: A, B");
            Test("T05 Bağımsız dersler", "SIRALANDI", "A:", "B:");
            Test("T06 Boş satır", "SIRALANDI", "A:", "", "B: A");
            Test("T07 İkili döngü", "DÖNGÜ", "A: B", "B: A");
            Test("T08 Kendine ön koşul", "DÖNGÜ", "A: A");
            Test("T09 Üçlü döngü", "DÖNGÜ", "A: C", "B: A", "C: B");
            Test("T10 Olmayan ders", "HATA", "A: X");
            Test("T11 Tekrar eden ders", "HATA", "A:", "A:");
            Test("T12 ':' eksik", "HATA", "A");

            var graf = Oku(new[] { "A:", "B: A" });
            bool reddetti = !Dogrula(graf, new List<string> { "B", "A" });
            Console.WriteLine("T13 Yanlış sırayı reddetme: " + (reddetti ? "Geçti" : "Kaldı"));
        }

        static void Test(string ad, string beklenen, params string[] girdi)
        {
            string sonuc;
            try
            {
                var graf = Oku(girdi);
                var sira = Sirala(graf);
                if (sira == null) sonuc = "DÖNGÜ";
                else sonuc = Dogrula(graf, sira) ? "SIRALANDI" : "YANLIŞ";
            }
            catch (Exception)
            {
                sonuc = "HATA";
            }

            Console.WriteLine(ad + " | beklenen: " + beklenen + " | sonuç: " + sonuc +
                              " | " + (sonuc == beklenen ? "Geçti" : "Kaldı"));
        }

        // ---------- ÖLÇÜM ----------
        static Dictionary<string, List<string>> Uret(int n, int onKosulSayisi)
        {
            var rastgele = new Random(42);
            var graf = new Dictionary<string, List<string>>();
            for (int i = 0; i < n; i++) graf.Add("D" + i, new List<string>());

            // ok hep küçük numaradan büyüğe gider, böylece döngü oluşmaz
            for (int i = 1; i < n; i++)
                for (int k = 0; k < onKosulSayisi; k++)
                    graf["D" + rastgele.Next(i)].Add("D" + i);

            return graf;
        }

        static void Olcum()
        {
            Sirala(Uret(100, 2));   // ısınma turu, ölçülmez

            foreach (int n in new[] { 100, 1000, 10000 })
            {
                foreach (int yogunluk in new[] { 2, 10 })
                {
                    long once = GC.GetTotalMemory(true);
                    var graf = Uret(n, yogunluk);
                    List<string> sira = null;
                    var sureler = new List<double>();

                    for (int t = 0; t < 5; t++)
                    {
                        var saat = Stopwatch.StartNew();
                        sira = Sirala(graf);
                        saat.Stop();
                        sureler.Add(saat.Elapsed.TotalMilliseconds);
                    }

                    // graf + sonuç listesinin kapladığı yaklaşık bellek
                    long bellek = (GC.GetTotalMemory(true) - once) / 1024;
                    sureler.Sort();

                    Console.WriteLine("n=" + n + " ön koşul=" + yogunluk +
                        " | medyan=" + sureler[2].ToString("F3") + " ms" +
                        " | bellek≈" + bellek + " KB" +
                        " | doğru=" + Dogrula(graf, sira));
                }
            }
        }
        
        }
}