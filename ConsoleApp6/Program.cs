using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KutuphaneSistemiIndexer
{


    public interface IKutuphaneKaynagi
    {
        string Ad { get; }
        string Tur { get; }
        string Kategori { get; }
        int YasSiniri { get; }
        int Puan { get; }
        string ISBN { get; }
        bool OduncAlindiMi { get; set; }
        string SuankiSahibi { get; set; }
        string TanitimGetir();
    }

    public class TemelKaynak : IKutuphaneKaynagi
    {
        public string Ad { get; private set; }
        public string Tur { get; private set; }
        public string Kategori { get; set; } = "Genel";
        public int YasSiniri { get; set; } = 0;
        public int Puan { get; set; } = 0;
        public bool OduncAlindiMi { get; set; } = false;
        public string SuankiSahibi { get; set; } = "";
        public string ISBN { get; private set; }

        public TemelKaynak(string ad, string tur)
        {
            Ad = ad;
            Tur = tur;
            Random rnd = new Random();
            ISBN = $"978-{rnd.Next(1000, 9999)}";
        }

        public string TanitimGetir() => $"[{Tur.ToUpper()}] {Ad}";
    }

    public abstract class KaynakDecorator : IKutuphaneKaynagi
    {
        protected IKutuphaneKaynagi _kaynak;
        public KaynakDecorator(IKutuphaneKaynagi kaynak)
        {
            _kaynak = kaynak;
        }

        public virtual string Ad => _kaynak.Ad;
        public virtual string Tur => _kaynak.Tur;
        public virtual string Kategori => _kaynak.Kategori;
        public virtual int YasSiniri => _kaynak.YasSiniri;
        public virtual int Puan => _kaynak.Puan;
        public virtual string ISBN => _kaynak.ISBN;

        public bool OduncAlindiMi
        {
            get => _kaynak.OduncAlindiMi;
            set => _kaynak.OduncAlindiMi = value;
        }

        public string SuankiSahibi
        {
            get => _kaynak.SuankiSahibi;
            set => _kaynak.SuankiSahibi = value;
        }

        public virtual string TanitimGetir() => _kaynak.TanitimGetir();
    }
    public class KategoriEkle : KaynakDecorator
    {
        string _kategori;
        public KategoriEkle(IKutuphaneKaynagi k, string kat) : base(k)
        {
            _kategori = kat;
        }
        public override string Kategori => _kategori;
        public override string TanitimGetir() => base.TanitimGetir() + $" | {_kategori}";
    }
    public class YasSiniriEkle : KaynakDecorator
    {
        int _yas;
        public YasSiniriEkle(IKutuphaneKaynagi k, int yas) : base(k)
        {
            _yas = yas;
        }
        public override int YasSiniri => _yas;
        public override string TanitimGetir() => base.TanitimGetir() + $" | +{_yas}";
    }

    public class PopulerlikEkle : KaynakDecorator
    {
        int _puan;
        public PopulerlikEkle(IKutuphaneKaynagi k, int puan) : base(k)
        {
            _puan = puan;
        }
        public override int Puan => _puan;
        public override string TanitimGetir() => base.TanitimGetir() + $" | {_puan}/10 Puan";
    }
    public class KutuphaneArsivi
    {
        private List<IKutuphaneKaynagi> _kaynaklar = new List<IKutuphaneKaynagi>();

        public void Ekle(IKutuphaneKaynagi kaynak)
        {
            _kaynaklar.Add(kaynak);
        }

        public List<IKutuphaneKaynagi> ListeyiGetir()
        {
            return _kaynaklar;
        }

        public int KaynakSayisi => _kaynaklar.Count;


        public IKutuphaneKaynagi this[int index]
        {
            get
            {
                if (index >= 0 && index < _kaynaklar.Count)
                    return _kaynaklar[index];
                return null;
            }
        }


        public IKutuphaneKaynagi this[string isbn]
        {
            get
            {
                return _kaynaklar.FirstOrDefault(k => k.ISBN == isbn);
            }
        }
    }

    public class OneriIstegi
    {
        public List<string> IstenenKategoriler { get; set; }
        public int KullaniciYasi { get; set; }
    }

    public abstract class OneriHandler
    {
        protected OneriHandler _sonrakiHalka;
        public void SonrakiHalka(OneriHandler halka) { _sonrakiHalka = halka; }
        public abstract List<IKutuphaneKaynagi> Isle(List<IKutuphaneKaynagi> kaynaklar, OneriIstegi istek);
    }

    public class KategoriHandler : OneriHandler
    {
        public override List<IKutuphaneKaynagi> Isle(List<IKutuphaneKaynagi> kaynaklar, OneriIstegi istek)
        {
            Console.WriteLine(">> [Analiz] Kategori tercihleri taranıyor...");
            if (istek.IstenenKategoriler == null || istek.IstenenKategoriler.Count == 0)
                return _sonrakiHalka != null ? _sonrakiHalka.Isle(kaynaklar, istek) : kaynaklar;

            var filtrelenmis = kaynaklar.Where(k => istek.IstenenKategoriler.Any(kat => kat.Trim().ToLower() == k.Kategori.ToLower())).ToList();
            if (_sonrakiHalka != null)
                return _sonrakiHalka.Isle(filtrelenmis, istek);
            return filtrelenmis;
        }
    }

    public class YasHandler : OneriHandler
    {
        public override List<IKutuphaneKaynagi> Isle(List<IKutuphaneKaynagi> kaynaklar, OneriIstegi istek)
        {
            Console.WriteLine(">> [Analiz] Yaş uygunluğu kontrol ediliyor...");
            var filtrelenmis = kaynaklar.Where(k => k.YasSiniri <= istek.KullaniciYasi).ToList();
            if (_sonrakiHalka != null)
                return _sonrakiHalka.Isle(filtrelenmis, istek);
            return filtrelenmis;
        }
    }

    public class PopulerlikHandler : OneriHandler
    {
        public override List<IKutuphaneKaynagi> Isle(List<IKutuphaneKaynagi> kaynaklar, OneriIstegi istek)
        {
            Console.WriteLine(">> [Analiz] Popülerliğe göre sıralanıyor...");
            return kaynaklar.Where(k => !k.OduncAlindiMi).OrderByDescending(k => k.Puan).ToList();
        }
    }



    public static class DatabaseManager
    {
        private static string durumDosyasi = "kitap_durumlari.txt";
        private static string logDosyasi = "gecmis_log.csv";

        public static void DurumlariYukle(KutuphaneArsivi arsiv)
        {
            if (!File.Exists(durumDosyasi)) return;

            string[] satirlar = File.ReadAllLines(durumDosyasi);
            foreach (var satir in satirlar)
            {
                var parca = satir.Split('|');
                if (parca.Length >= 3)
                {
                    var kitapAdi = parca[0];
                    var doluMu = bool.Parse(parca[1]);
                    var sahibi = parca[2];
                    var kitap = arsiv.ListeyiGetir().FirstOrDefault(k => k.Ad == kitapAdi);
                    if (kitap != null)
                    {
                        kitap.OduncAlindiMi = doluMu;
                        kitap.SuankiSahibi = sahibi;
                    }
                }
            }
        }

        public static void DurumlariKaydet(KutuphaneArsivi arsiv)
        {
            List<string> satirlar = new List<string>();
            foreach (var k in arsiv.ListeyiGetir())
            {
                satirlar.Add($"{k.Ad}|{k.OduncAlindiMi}|{k.SuankiSahibi}");
            }
            File.WriteAllLines(durumDosyasi, satirlar);
        }

        public static void LogEkle(string user, string action, string detail)
        {
            File.AppendAllText(logDosyasi, $"{DateTime.Now},{user},{action},{detail}\n");
        }
    }


    class Program
    {
        static string currentUser = "";
        static int userAge = 0;
        static DateTime? cezaBitisTarihi = null;

        static void Main()
        {

            KutuphaneArsivi arsiv = SetupData();

            DatabaseManager.DurumlariYukle(arsiv);

            var h1_Kategori = new KategoriHandler();
            var h2_Yas = new YasHandler();
            var h3_Populerlik = new PopulerlikHandler();
            h1_Kategori.SonrakiHalka(h2_Yas);
            h2_Yas.SonrakiHalka(h3_Populerlik);

            Console.WriteLine("***************************************");
            Console.WriteLine("* AKILLI KÜTÜPHANE SİSTEMİ  *");
            Console.WriteLine("***************************************");
            Console.Write("Kullanıcı Adı: ");
            currentUser = Console.ReadLine();
            Console.Write("Yaşınız: ");
            int.TryParse(Console.ReadLine(), out userAge);

            while (true)
            {
                Console.WriteLine($"\nHoşgeldin {currentUser} (Yaş: {userAge}).");

                if (cezaBitisTarihi != null)
                {
                    if (DateTime.Now < cezaBitisTarihi)
                        Console.WriteLine($"[!] CEZALISINIZ! Bitiş: {cezaBitisTarihi}");
                    else
                        cezaBitisTarihi = null;
                }

                Console.WriteLine("1. Ödünç Al");
                Console.WriteLine("2. İade Et");
                Console.WriteLine("3. Bana Kitap Öner");
                Console.WriteLine("4. ISBN ile Kitap Ara ");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçim: ");
                var secim = Console.ReadLine();

                if (secim == "1") BorrowItem(arsiv);
                else if (secim == "2") ReturnItem(arsiv);
                else if (secim == "3") RecommendBook(arsiv, h1_Kategori);
                else if (secim == "4") SearchByISBN(arsiv);
                else if (secim == "5") break;
            }
        }

        static void BorrowItem(KutuphaneArsivi arsiv)
        {
            if (cezaBitisTarihi != null && DateTime.Now < cezaBitisTarihi)
            {
                Console.WriteLine($"\n[YASAK] Cezalısınız! {cezaBitisTarihi}");
                return;
            }

            Console.WriteLine("\n--- ESER LİSTESİ ---");
            for (int i = 0; i < arsiv.KaynakSayisi; i++)
            {

                var k = arsiv[i];

                string durum = k.OduncAlindiMi ? $"[DOLU - {k.SuankiSahibi}]" : "[MÜSAİT]";
                if (k.YasSiniri > userAge) durum = "[YETERSİZ YAŞ]";

                Console.WriteLine($"{i + 1}. {durum} {k.TanitimGetir()} [ISBN: {k.ISBN}]");
            }

            Console.Write("Hangi numara: ");
            if (int.TryParse(Console.ReadLine(), out int no) && no > 0 && no <= arsiv.KaynakSayisi)
            {
                var item = arsiv[no - 1];

                if (item.YasSiniri > userAge) { Console.WriteLine("Yaş uygun değil!"); return; }

                if (!item.OduncAlindiMi)
                {
                    item.OduncAlindiMi = true;
                    item.SuankiSahibi = currentUser;
                    Console.WriteLine($"Eser size tanımlandı. (ISBN: {item.ISBN})");
                    DatabaseManager.DurumlariKaydet(arsiv);
                    DatabaseManager.LogEkle(currentUser, "ALDI", item.Ad);
                }
                else Console.WriteLine("Bu eser şu an müsait değil!");
            }
        }
        static void ReturnItem(KutuphaneArsivi arsiv)
        {
            Console.WriteLine("\n--- İADE EDEBİLECEĞİNİZ ESERLER ---");
            var sendekiler = arsiv.ListeyiGetir().Where(x => x.SuankiSahibi == currentUser).ToList();

            if (sendekiler.Count == 0) { Console.WriteLine("Elinizde eser yok."); return; }

            for (int i = 0; i < sendekiler.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {sendekiler[i].TanitimGetir()}");
            }

            Console.Write("Hangisini iade ediyorsun (Sıra No): ");
            if (int.TryParse(Console.ReadLine(), out int no) && no > 0 && no <= sendekiler.Count)
            {
                var item = sendekiler[no - 1];

                Console.Write("Bu eseri kaç gündür elinizde tutuyorsunuz?: ");
                if (int.TryParse(Console.ReadLine(), out int gunSayisi))
                {
                    if (gunSayisi > 7)
                    {
                        int gecikme = gunSayisi - 7;
                        cezaBitisTarihi = DateTime.Now.AddDays(gecikme);
                        Console.WriteLine($"[GECİKME] {gecikme} gün ceza aldınız.");
                        DatabaseManager.LogEkle(currentUser, "CEZA", $"{gecikme} gün");
                    }
                    else
                    {
                        Console.WriteLine("Teşekkürler.");
                        DatabaseManager.LogEkle(currentUser, "IADE", item.Ad);
                    }
                }

                item.OduncAlindiMi = false;
                item.SuankiSahibi = "";
                Console.WriteLine("İade tamamlandı.");
                DatabaseManager.DurumlariKaydet(arsiv);
            }
        }
        static void RecommendBook(KutuphaneArsivi arsiv, OneriHandler baslangicHalkasi)
        {
            Console.WriteLine("\n--- AKILLI KİTAP ÖNERİSİ ---");
            Console.Write("Kategorileri virgülle ayırarak yazın (Örn: Bilim, Roman): ");
            string giris = Console.ReadLine();

            OneriIstegi istek = new OneriIstegi();
            istek.KullaniciYasi = userAge;
            istek.IstenenKategoriler = giris.Split(',').ToList();


            var sonuclar = baslangicHalkasi.Isle(arsiv.ListeyiGetir(), istek);

            Console.WriteLine($"\n--- SİZE ÖZEL ÖNERİLERİMİZ ({sonuclar.Count} Eser) ---");
            if (sonuclar.Count == 0) Console.WriteLine("Uygun eser bulunamadı.");
            else
            {
                foreach (var eser in sonuclar)
                {
                    Console.WriteLine($"⭐ {eser.Ad} (ISBN: {eser.ISBN}) - Puan: {eser.Puan}");
                }
                DatabaseManager.LogEkle(currentUser, "ONERI", giris);
            }
        }
        static void SearchByISBN(KutuphaneArsivi arsiv)
        {
            Console.WriteLine("\n--- ISBN ARAMA MOTORU ---");
            Console.Write("Aramak istediğiniz ISBN numarasını girin (Örn: 978-4567): ");
            string girilenISBN = Console.ReadLine();
            var bulunanKitap = arsiv[girilenISBN];

            if (bulunanKitap != null)
            {
                Console.WriteLine("\n>>> BULUNAN ESER <<<");
                Console.WriteLine($"Ad: {bulunanKitap.Ad}");
                Console.WriteLine($"Kategori: {bulunanKitap.Kategori}");
                Console.WriteLine($"Durum: {(bulunanKitap.OduncAlindiMi ? "DOLU" : "MÜSAİT")}");
            }
            else
            {
                Console.WriteLine("Bu ISBN numarasına ait kayıt bulunamadı.");
            }
        }
        static KutuphaneArsivi SetupData()
        {
            KutuphaneArsivi arsiv = new KutuphaneArsivi();
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Dune", "Kitap"), "Bilim Kurgu"), 13), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Fahrenheit 451", "Kitap"), "Bilim Kurgu"), 13), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Nutuk", "Kitap"), "Tarih"), 0), 10));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Sapiens", "Kitap"), "Tarih"), 18), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Suç ve Ceza", "Kitap"), "Roman"), 18), 10));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Sefiller", "Kitap"), "Roman"), 13), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Atomik Alışkanlık", "Kitap"), "Kişisel Gel."), 0), 10));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("İktidar", "Kitap"), "Kişisel Gel."), 18), 7));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("O (IT)", "Kitap"), "Korku"), 18), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Hayvan Mezarlığı", "Kitap"), "Korku"), 18), 7));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Bilim ve Teknik", "Dergi"), "Bilim"), 0), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Popular Science", "Dergi"), "Bilim"), 0), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Vogue", "Dergi"), "Moda"), 13), 7));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Elle", "Dergi"), "Moda"), 18), 6));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("National Geo", "Dergi"), "Doğa"), 0), 10));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Atlas", "Dergi"), "Doğa"), 0), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Socrates", "Dergi"), "Spor"), 0), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Fanatik", "Dergi"), "Spor"), 0), 5));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Chip", "Dergi"), "Teknoloji"), 13), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Wired", "Dergi"), "Teknoloji"), 13), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Yapay Zeka Etikleri", "Tez"), "Yazılım"), 18), 7));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Blockchain Yapısı", "Tez"), "Yazılım"), 0), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Kanser Tedavileri", "Tez"), "Tıp"), 18), 9));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Gen Terapisi", "Tez"), "Tıp"), 18), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Anayasa Hukuku", "Tez"), "Hukuk"), 18), 6));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Ticaret Kanunu", "Tez"), "Hukuk"), 0), 5));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Akıllı Şehirler", "Tez"), "Mimari"), 0), 7));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Sürdürülebilir Yapı", "Tez"), "Mimari"), 0), 6));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Montessori Eğitimi", "Tez"), "Eğitim"), 0), 8));
            arsiv.Ekle(new PopulerlikEkle(new YasSiniriEkle(new KategoriEkle(new TemelKaynak("Uzaktan Eğitim", "Tez"), "Eğitim"), 0), 9));

            return arsiv;
        }
    }
}