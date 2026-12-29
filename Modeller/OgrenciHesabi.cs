using BankaVeHesapYonetimSistemi.Hatalar;

namespace BankaVeHesapYonetimSistemi.Modeller;

public class OgrenciHesabi : Hesap
{
    public string Okul { get; }

    public OgrenciHesabi(string hesapNo, Musteri sahip, string okul)
        : base(hesapNo, sahip)
    {
        if (string.IsNullOrWhiteSpace(okul))
        {
            throw new GecersizIslemException("Okul adı boş olamaz.");
        }

        Okul = okul.Trim();
    }

    public override decimal CekimLimiti()
    {
        return Math.Max(0, Math.Min(Bakiye, 2000m));
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Öğrenci | Okul: {Okul}";
    }
}
