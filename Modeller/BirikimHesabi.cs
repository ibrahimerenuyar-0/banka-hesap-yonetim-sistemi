using BankaVeHesapYonetimSistemi.Hatalar;

namespace BankaVeHesapYonetimSistemi.Modeller;

public class BirikimHesabi : Hesap
{
    public decimal FaizOrani { get; }

    public BirikimHesabi(string hesapNo, Musteri sahip, decimal faizOrani)
        : base(hesapNo, sahip)
    {
        if (faizOrani < 0)
        {
            throw new GecersizIslemException("Faiz oranı negatif olamaz.");
        }

        FaizOrani = faizOrani;
    }

    public override decimal CekimLimiti()
    {
        return Math.Max(0, Bakiye);
    }

    public void FaizEkle()
    {
        IslemIcinAktifOlmali();
        if (Bakiye > 0 && FaizOrani > 0)
        {
            ParaYatir(Bakiye * FaizOrani);
        }
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Birikim | Aylık faiz: {FaizOrani:P2}";
    }
}
