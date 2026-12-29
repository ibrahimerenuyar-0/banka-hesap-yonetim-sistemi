using BankaVeHesapYonetimSistemi.Hatalar;

namespace BankaVeHesapYonetimSistemi.Modeller;

public class VadesizHesap : Hesap
{
    public decimal EkHesapLimiti { get; }

    public VadesizHesap(string hesapNo, Musteri sahip, decimal ekHesapLimiti)
        : base(hesapNo, sahip)
    {
        if (ekHesapLimiti < 0)
        {
            throw new GecersizIslemException("Ek hesap limiti negatif olamaz.");
        }

        EkHesapLimiti = ekHesapLimiti;
    }

    public override decimal CekimLimiti()
    {
        return Math.Max(0, Bakiye + EkHesapLimiti);
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Vadesiz | Ek hesap limiti: {EkHesapLimiti:C2}";
    }
}
