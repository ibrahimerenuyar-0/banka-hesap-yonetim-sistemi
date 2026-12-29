using BankaVeHesapYonetimSistemi.Arayuzler;
using BankaVeHesapYonetimSistemi.Hatalar;

namespace BankaVeHesapYonetimSistemi.Modeller;

public abstract class Hesap : IAranabilir
{
    private static int _sonrakiId;

    public int Id { get; }
    public string HesapNo { get; }
    public Musteri Sahip { get; }
    public decimal Bakiye { get; private set; }
    public HesapDurumu Durum { get; private set; }
    public DateTime AcilisTarihi { get; }

    protected Hesap(string hesapNo, Musteri sahip)
    {
        if (string.IsNullOrWhiteSpace(hesapNo))
        {
            throw new GecersizIslemException("Hesap numarası boş olamaz.");
        }

        Sahip = sahip ?? throw new GecersizIslemException("Hesap sahibi belirtilmelidir.");
        Id = Interlocked.Increment(ref _sonrakiId);
        HesapNo = hesapNo.Trim();
        Durum = HesapDurumu.Aktif;
        AcilisTarihi = DateTime.Today;
    }

    public abstract decimal CekimLimiti();

    public void ParaYatir(decimal tutar)
    {
        IslemIcinAktifOlmali();
        if (tutar <= 0)
        {
            throw new GecersizIslemException("Yatırılacak tutar sıfırdan büyük olmalıdır.");
        }

        Bakiye += tutar;
    }

    public void ParaCek(decimal tutar)
    {
        IslemIcinAktifOlmali();
        if (tutar <= 0)
        {
            throw new GecersizIslemException("Çekilecek tutar sıfırdan büyük olmalıdır.");
        }

        if (tutar > CekimLimiti())
        {
            throw new GecersizIslemException($"Bu hesaptan en fazla {CekimLimiti():C2} çekilebilir.");
        }

        Bakiye -= tutar;
    }

    internal void Kapat()
    {
        IslemIcinAktifOlmali();
        if (Bakiye != 0)
        {
            throw new GecersizIslemException("Bakiyesi sıfır olmayan hesap kapatılamaz.");
        }

        Durum = HesapDurumu.Kapali;
    }

    protected void IslemIcinAktifOlmali()
    {
        if (Durum != HesapDurumu.Aktif)
        {
            throw new GecersizIslemException("Kapalı hesapta işlem yapılamaz.");
        }
    }

    public bool Eslesir(string metin)
    {
        return HesapNo.Contains(metin, StringComparison.OrdinalIgnoreCase)
            || Sahip.Eslesir(metin)
            || Id.ToString().Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return $"Hesap #{Id} | {HesapNo} | Sahibi: {Sahip.AdSoyad} | Bakiye: {Bakiye:C2} | Durum: {Durum}";
    }
}
