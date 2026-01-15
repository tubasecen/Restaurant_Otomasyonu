namespace ConsoleApp39
{
    internal class Program
    {
        
        

            static void Main(string[] args)
            {
                Menu menu = new Menu();
                Masa masa = new Masa();
                Rapor rapor = new Rapor();

                Console.WriteLine("RESTORANA HOŞGELDİNİZ");

                Console.Write("\nKaç müşteri var?: ");
                int musteriSayisi = int.Parse(Console.ReadLine());

                while (musteriSayisi <= 0)
                {
                    Console.Write("Pozitif sayı girin: ");
                    musteriSayisi = int.Parse(Console.ReadLine());
                }

                
                for (int i = 1; i <= musteriSayisi; i++)
                {
                    Console.WriteLine($"{i}. Müşteri siparişi:");

                    bool devam = true;

                    while (devam)
                    {
                        menu.MenuGoster();

                        Console.Write("Seçiminiz (1-5): ");
                        int secim = int.Parse(Console.ReadLine());

                        while (secim < 1 || secim > 5)
                        {
                            Console.Write("Lütfen 1-5 arasında seçim yapın: ");
                            secim = int.Parse(Console.ReadLine());
                        }

                        string urun = menu.adlar[secim - 1];
                        double fiyat = menu.fiyatlar[secim - 1];

                        rapor.SiparisKaydet(urun);
                        masa.toplam += fiyat;

                        Console.Write("Başka bir isteğiniz var mı? (e/h): ");
                        string cevap = Console.ReadLine();

                        if (cevap.ToLower() == "h")
                        {
                            devam = false;
                        }
                    }
                }

                
                Console.WriteLine("=== Z RAPORU ===");
                Console.WriteLine("Toplam Hesap: " + masa.toplam + " TL");
                rapor.EnCokYenen();
            }
        }

        
        class Menu
        {
            public string[] adlar = { "Mercimek", "Brokoli", "Somon", "Trileçe", "Mevsim Salata" };
            public double[] fiyatlar = { 40, 55, 120, 65, 45 };

            public void MenuGoster()
            {
                Console.WriteLine("--- MENÜ ---");
                for (int i = 0; i < adlar.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + adlar[i] + " - " + fiyatlar[i] + " TL");
                }
            }
        }

   
        class Masa
        {
            public double toplam = 0;
        }

     
        class Rapor
        {
            string[] siparisler = new string[999];
            int sayac = 0;

            public void SiparisKaydet(string urun)
            {
                siparisler[sayac] = urun;
                sayac++;
            }

            public void EnCokYenen()
            {
                string enCok = "";
                int enCokAdet = 0;

                for (int i = 0; i < sayac; i++)
                {
                    int adet = 0;

                    for (int j = 0; j < sayac; j++)
                    {
                        if (siparisler[i] == siparisler[j])
                            adet++;
                    }

                    if (adet > enCokAdet)
                    {
                        enCokAdet = adet;
                        enCok = siparisler[i];
                    }
                }

                Console.WriteLine("En Çok Tercih Edilen: " + enCok + " (" + enCokAdet + " adet)");
            }

        }
    
}
        
    
