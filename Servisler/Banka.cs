using System.Text;
using BankaVeHesapYonetimSistemi.Arayuzler;
using BankaVeHesapYonetimSistemi.Hatalar;
using BankaVeHesapYonetimSistemi.Modeller;

namespace BankaVeHesapYonetimSistemi.Servisler;

public class Banka
{
    private readonly List<Musteri> _musteriler = [];
    private readonly List<Hesap> _hesaplar = [];
    private int _sonrakiHesapNo = 1;

    public IReadOnlyList<Musteri> Musteriler => _musteriler.AsReadOnly();
    public IReadOnlyList<Hesap> Hesaplar => _hesaplar.AsReadOnly();

    public Musteri MusteriEkle(string adSoyad, string tcKimlikNo)
    {
        if (_musteriler.Any(m => m.TcKimlikNo == tcKimlikNo))
        {
            throw new GecersizIslemException("Bu TC kimlik numarasıyla kayıtlı bir müşteri zaten var.");
        }

        var musteri = new Musteri(adSoyad, tcKimlikNo);
        _musteriler.Add(musteri);
        return musteri;
    }

    public Hesap HesapAc(
        int musteriId,
        HesapTuru hesapTuru,
        decimal acilisBakiyesi = 0,
        decimal ekHesapLimiti = 1000,
        decimal faizOrani = 0.02m,
        string? okul = null)
    {
        var musteri = MusteriBul(musteriId);
        if (musteri.Hesaplar.Count >= 3)
        {
            throw new GecersizIslemException("Bir müşterinin en fazla 3 hesabı olabilir.");
        }

        if (acilisBakiyesi < 0)
        {
            throw new GecersizIslemException("Açılış bakiyesi negatif olamaz.");
        }

        var hesapNo = $"TR{_sonrakiHesapNo++:0000000000}";
        Hesap hesap = hesapTuru switch
        {
            HesapTuru.Vadesiz => new VadesizHesap(hesapNo, musteri, ekHesapLimiti),
            HesapTuru.Birikim => new BirikimHesabi(hesapNo, musteri, faizOrani),
            HesapTuru.Ogrenci => new OgrenciHesabi(hesapNo, musteri, okul ?? string.Empty),
            _ => throw new GecersizIslemException("Geçersiz hesap türü seçildi.")
        };

        if (acilisBakiyesi > 0)
        {
            hesap.ParaYatir(acilisBakiyesi);
        }

        _hesaplar.Add(hesap);
        musteri.HesapEkle(hesap);
        return hesap;
    }

    public IReadOnlyList<IAranabilir> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new GecersizIslemException("Aranacak metin boş olamaz.");
        }

        var aramaMetni = metin.Trim();
        return _musteriler.Cast<IAranabilir>()
            .Concat(_hesaplar)
            .Where(kayit => kayit.Eslesir(aramaMetni))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<IAranabilir> TumKayitlariGetir()
    {
        return _musteriler.Cast<IAranabilir>()
            .Concat(_hesaplar)
            .ToList()
            .AsReadOnly();
    }

    public void ParaYatir(int hesapId, decimal tutar)
    {
        HesapBul(hesapId).ParaYatir(tutar);
    }

    public void ParaCek(int hesapId, decimal tutar)
    {
        HesapBul(hesapId).ParaCek(tutar);
    }

    public void HesapKapat(int hesapId)
    {
        HesapBul(hesapId).Kapat();
    }

    public void AylikFaizEkle()
    {
        foreach (var hesap in _hesaplar.OfType<BirikimHesabi>())
        {
            if (hesap.Durum == HesapDurumu.Aktif)
            {
                hesap.FaizEkle();
            }
        }
    }

    public string MusteriBakiyeRaporu()
    {
        var rapor = new StringBuilder();
        decimal toplamMevduat = 0;

        foreach (var musteri in _musteriler)
        {
            var toplamBakiye = musteri.Hesaplar.Sum(hesap => hesap.Bakiye);
            toplamMevduat += toplamBakiye;
            rapor.AppendLine(
                $"{musteri.AdSoyad} | Hesap sayısı: {musteri.Hesaplar.Count} | Toplam bakiye: {toplamBakiye:C2}");
        }

        rapor.Append($"Bankanın toplam mevduatı: {toplamMevduat:C2}");
        return rapor.ToString();
    }

    private Musteri MusteriBul(int musteriId)
    {
        return _musteriler.FirstOrDefault(musteri => musteri.Id == musteriId)
            ?? throw new GecersizIslemException($"#{musteriId} numaralı müşteri bulunamadı.");
    }

    private Hesap HesapBul(int hesapId)
    {
        return _hesaplar.FirstOrDefault(hesap => hesap.Id == hesapId)
            ?? throw new GecersizIslemException($"#{hesapId} numaralı hesap bulunamadı.");
    }
}
