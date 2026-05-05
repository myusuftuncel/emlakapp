using System;
using System.Collections.Generic;
using Sube1.EmlakciLib; // Kütüphaneni buraya dahil ettik

namespace Sube1.EmlakciApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region
            /*
            // var evim = new Ev();
            // Console.WriteLine("Oda sayısı giriniz:");
            //evim.SetOdaSayisi(int.Parse(Console.ReadLine()));

            // //int sayi = 5;//SET
            // //Console.WriteLine(sayi);//GET
            // //evim.semt = "Gazi";

            // Console.WriteLine(evim.GetOdaSayisi());
            // //Console.WriteLine(evim.EvBilgileri());
            // Console.ReadKey();

            // evim.Semt = "Gazi";
            // Console.WriteLine(evim.Semt);

            //Ev evim = new Ev();
            //Ev evim2 = new Ev();
            //Ev evim3 = new Ev(2, 2, 120);

            //Ev.Sayac = 5;
            //Console.WriteLine($"Bellekteki Ev Sayısı:{Ev.Sayac}");

            //var se = new SatilikEv();
            // se.Semt = "Gazi";
            // se.SetAlan(100);
            // se.Katno = 2;
            // se.Odasayisi = 3;
            // se.Satisfiyat = 100000;
            // Console.WriteLine(se.EvBilgileri()); 

            // var kiralikEv = new KiralikEv();
            // Console.WriteLine("Semt:");
            // kiralikEv.Semt = Console.ReadLine(); 
            // kiralikEv.SetAlan(DoubleDegerAl("Alan:"));
            // kiralikEv.Katno = IntDegerAl("Kat No:");
            // kiralikEv.Odasayisi = IntDegerAl("Oda Sayısı:");
            // kiralikEv.Kira = DoubleDegerAl("Kira Fiyatı:");
            // kiralikEv.Depozito = DoubleDegerAl("Depozito:");
            // kiralikEvlerListesi.Add(kiralikEv);
            */
            #endregion

            List<Ev> evlerListesi = new List<Ev>();

            Console.WriteLine("=== EMLAK OTOMASYONUNA HOŞ GELDİNİZ ===\n");

            while (true)
            {
                Console.WriteLine("Lütfen eklemek istediğiniz ev tipini seçin:");
                Console.WriteLine("1 - Kiralık Ev");
                Console.WriteLine("2 - Satılık Ev");
                Console.Write("Seçiminiz (1/2): ");
                string secimTip = Console.ReadLine();

                if (secimTip != "1" && secimTip != "2")
                {
                    Console.WriteLine("\nHatalı tuşlama yaptınız! Lütfen sadece 1 veya 2'ye basınız.\n");
                    continue; 
                }

                Console.WriteLine("\n--- EV BİLGİLERİNİ GİRİNİZ ---");
                Console.Write("Semt: ");
                string semt = Console.ReadLine();
                double alan = DoubleDegerAl("Alan (m2): ");
                int katNo = IntDegerAl("Kat No: ");
                int odaSayisi = IntDegerAl("Oda Sayısı: ");

                if (secimTip == "1")
                {
                    var kiralikEv = new KiralikEv();
                    kiralikEv.Semt = semt;
                    kiralikEv.SetAlan(alan);    
                    kiralikEv.Katno = katNo;    
                    kiralikEv.Odasayisi = odaSayisi;

                    kiralikEv.Kira = DoubleDegerAl("Kira Fiyatı: ");
                    kiralikEv.Depozito = DoubleDegerAl("Depozito: ");

                    evlerListesi.Add(kiralikEv);
                    Console.WriteLine("\nKiralık ev başarıyla listeye eklendi!");
                }
                else if (secimTip == "2")
                {
                    var satilikEv = new SatilikEv();
                    satilikEv.Semt = semt;
                    satilikEv.SetAlan(alan);
                    satilikEv.Katno = katNo;
                    satilikEv.Odasayisi = odaSayisi;

                    satilikEv.Satisfiyat = IntDegerAl("Satış Fiyatı: "); 

                    evlerListesi.Add(satilikEv);
                    Console.WriteLine("\nSatılık ev başarıyla listeye eklendi!");
                }

                Console.WriteLine("\nBaşka bir ev eklemek istiyor musunuz? (E/H)");
                string secim = Console.ReadLine().ToUpper();

                if (secim == "H")
                {
                    Console.WriteLine("\nKayıt işlemi sonlandırıldı. Bilgiler getiriliyor...\n");
                    break;
                }

                Console.WriteLine("\n**************************************************\n");
            }

            Console.WriteLine("========== SİSTEME GİRİLEN TÜM EVLER ==========\n");

            foreach (var ev in evlerListesi)
            {
                if (ev is KiralikEv)
                    Console.WriteLine("--- KİRALIK ---");
                else if (ev is SatilikEv)
                    Console.WriteLine("--- SATILIK ---");

                Console.WriteLine(ev.EvBilgileri());
            }
        }

        static int IntDegerAl(string mesaj)
        {
            int sayi;
            while (true)
            {
                Console.Write(mesaj);
                if (int.TryParse(Console.ReadLine(), out sayi))
                    return sayi;

                Console.WriteLine("Hatalı giriş! Lütfen geçerli bir tam sayı giriniz.\n");
            }
        }

        static double DoubleDegerAl(string mesaj)
        {
            double sayi;
            while (true)
            {
                Console.Write(mesaj);
                if (double.TryParse(Console.ReadLine(), out sayi))
                    return sayi;

                Console.WriteLine("Hatalı giriş! Lütfen geçerli bir sayı giriniz.\n");
            }
        }
    }
}

//null: değersiz
//Class'lar referans tipi veri tipleridir.Referans tipleri veriler, HEAP bölgesinde tutulur ve null değer alabilirler. Null referanslar üstünden işlem yapılırsa, Runtime sırasında NullReferenceException hatası alınır.
//Constructor-Yapıcı Metod-Kurucu Metod: Class içinde tanımlanan field'lara varsayılan değer atamasını yapan metodlardır. Bu metodlar class içinde her zaman bulunurlar. Bir classtan nesne türetilir türetilmez çalışan ilk metoddur.