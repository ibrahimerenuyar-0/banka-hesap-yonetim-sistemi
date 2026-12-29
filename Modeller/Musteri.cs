using System.Text.RegularExpressions;
using BankaVeHesapYonetimSistemi.Arayuzler;
using BankaVeHesapYonetimSistemi.Hatalar;

namespace BankaVeHesapYonetimSistemi.Modeller;

public class Musteri : IAranabilir
{
    private static int _sonrakiId;
    private readonly List<Hesap> _hesaplar = [];

    public int Id { get; }
    public string AdSoyad { get; }
    public string TcKimlikNo { get; }
    public IReadOnlyList<Hesap> Hesaplar => _hesaplar.AsReadOnly();

    public Musteri(string adSoyad, string tcKimlikNo)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            throw new GecersizIslemException("Müşteri adı boş olamaz.");
        }

        if (tcKimlikNo is null || !Regex.IsMatch(tcKimlikNo, @"^\d{11}$"))
        {
            throw new GecersizIslemException("TC kimlik numarası 11 haneli rakamlardan oluşmalıdır.");
        }

        Id = Interlocked.Increment(ref _sonrakiId);
        AdSoyad = adSoyad.Trim();
        TcKimlikNo = tcKimlikNo;
    }

    internal void HesapEkle(Hesap hesap)
    {
        _hesaplar.Add(hesap);
    }

    public bool Eslesir(string metin)
    {
        return AdSoyad.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
            || TcKimlikNo.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return $"Müşteri #{Id} | {AdSoyad} | TC: {TcKimlikNo} | Hesap sayısı: {_hesaplar.Count}";
    }
}
