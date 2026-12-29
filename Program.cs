using System.Globalization;
using BankaVeHesapYonetimSistemi.Hatalar;
using BankaVeHesapYonetimSistemi.Modeller;
using BankaVeHesapYonetimSistemi.Servisler;

var banka = new Banka();
OrnekVeriOlusturucu.Olustur(banka);

while (true)
{
    MenuyuGoster();
    string secim;
    try
    {
        secim = MetinOku("Seçiminiz: ");
    }
    catch (EndOfStreamException)
    {
        return;
    }

    try
    {
        switch (secim)
        {
            case "1":
                MusteriEkle(banka);
                break;
            case "2":
                HesapAc(banka);
                break;
            case "3":
                TumunuListele(banka);
                break;
            case "4":
                Ara(banka);
                break;
            case "5":
                ParaYatir(banka);
                break;
            case "6":
                ParaCek(banka);
                break;
            case "7":
                Console.WriteLine();
                Console.WriteLine(banka.MusteriBakiyeRaporu());
                break;
            case "8":
                HesapKapat(banka);
                break;
            case "9":
                banka.AylikFaizEkle();
                Console.WriteLine("Aktif birikim hesaplarına aylık faiz eklendi.");
                break;
            case "0":
                Console.WriteLine("Programı kapatmak için Enter'a basın.");
                Console.ReadLine();
                return;
            default:
                Console.WriteLine("Geçersiz seçim. Menüdeki seçeneklerden birini girin.");
                break;
        }
    }
    catch (GecersizIslemException hata)
    {
        Console.WriteLine($"İşlem yapılamadı: {hata.Message}");
    }
    catch (EndOfStreamException)
    {
        return;
    }

    Console.WriteLine();
    Console.Write("Menüye dönmek için Enter'a basın...");
    Console.ReadLine();
}

static void MenuyuGoster()
{
    Console.WriteLine("=== Banka ve Hesap Yönetim Sistemi ===");
    Console.WriteLine("1. Müşteri ekle");
    Console.WriteLine("2. Hesap aç");
    Console.WriteLine("3. Tümünü listele");
    Console.WriteLine("4. Ara");
    Console.WriteLine("5. Para yatır");
    Console.WriteLine("6. Para çek");
    Console.WriteLine("7. Müşteri bakiye raporu");
    Console.WriteLine("8. Hesap kapat");
    Console.WriteLine("9. Birikim hesaplarına aylık faiz ekle");
    Console.WriteLine("0. Çıkış");
}

static void MusteriEkle(Banka banka)
{
    var adSoyad = MetinOku("Ad soyad: ");
    var tcKimlikNo = MetinOku("11 haneli TC kimlik numarası: ");
    banka.MusteriEkle(adSoyad, tcKimlikNo);
    Console.WriteLine("Müşteri eklendi.");
}

static void HesapAc(Banka banka)
{
    var musteriId = SayiOku("Müşteri ID: ");
    Console.WriteLine("Hesap türü: 1. Vadesiz  2. Birikim  3. Öğrenci");
    var tur = MetinOku("Seçiminiz: ") switch
    {
        "1" => HesapTuru.Vadesiz,
        "2" => HesapTuru.Birikim,
        "3" => HesapTuru.Ogrenci,
        _ => throw new GecersizIslemException("Geçersiz hesap türü seçildi.")
    };

    var acilisBakiyesi = TutarOku("Açılış bakiyesi (0 olabilir): ");
    var ekHesapLimiti = 1000m;
    var faizOrani = 0.02m;
    string? okul = null;

    switch (tur)
    {
        case HesapTuru.Vadesiz:
            ekHesapLimiti = TutarOku("Ek hesap limiti: ");
            break;
        case HesapTuru.Birikim:
            faizOrani = TutarOku("Aylık faiz oranı (yüzde, ör. 2): ") / 100m;
            break;
        case HesapTuru.Ogrenci:
            okul = MetinOku("Okul adı: ");
            break;
    }

    var hesap = banka.HesapAc(musteriId, tur, acilisBakiyesi, ekHesapLimiti, faizOrani, okul);
    Console.WriteLine($"Hesap açıldı: {hesap}");
}

static void TumunuListele(Banka banka)
{
    var kayitlar = banka.TumKayitlariGetir();
    if (kayitlar.Count == 0)
    {
        Console.WriteLine("Listelenecek kayıt yok.");
        return;
    }

    foreach (var kayit in kayitlar)
    {
        Console.WriteLine(kayit);
    }
}

static void Ara(Banka banka)
{
    var metin = MetinOku("Müşteri adı, TC, hesap numarası veya ID: ");
    var sonuclar = banka.Ara(metin);
    if (sonuclar.Count == 0)
    {
        Console.WriteLine("Eşleşen kayıt bulunamadı.");
        return;
    }

    foreach (var sonuc in sonuclar)
    {
        Console.WriteLine(sonuc);
    }
}

static void ParaYatir(Banka banka)
{
    var hesapId = SayiOku("Hesap ID: ");
    var tutar = TutarOku("Yatırılacak tutar: ");
    banka.ParaYatir(hesapId, tutar);
    Console.WriteLine("Para yatırma işlemi başarılı.");
}

static void ParaCek(Banka banka)
{
    var hesapId = SayiOku("Hesap ID: ");
    var tutar = TutarOku("Çekilecek tutar: ");
    banka.ParaCek(hesapId, tutar);
    Console.WriteLine("Para çekme işlemi başarılı.");
}

static void HesapKapat(Banka banka)
{
    var hesapId = SayiOku("Kapatılacak hesap ID: ");
    banka.HesapKapat(hesapId);
    Console.WriteLine("Hesap kapatıldı.");
}

static string MetinOku(string mesaj)
{
    Console.Write(mesaj);
    return Console.ReadLine() ?? throw new EndOfStreamException();
}

static int SayiOku(string mesaj)
{
    while (true)
    {
        var giris = MetinOku(mesaj);
        if (int.TryParse(giris, out var sayi))
        {
            return sayi;
        }

        Console.WriteLine("Geçerli bir tam sayı girin.");
    }
}

static decimal TutarOku(string mesaj)
{
    while (true)
    {
        var giris = MetinOku(mesaj);
        if (decimal.TryParse(giris, NumberStyles.Number, CultureInfo.CurrentCulture, out var tutar))
        {
            return tutar;
        }

        Console.WriteLine("Geçerli bir tutar girin.");
    }
}
