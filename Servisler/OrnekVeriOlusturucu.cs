using BankaVeHesapYonetimSistemi.Modeller;

namespace BankaVeHesapYonetimSistemi.Servisler;

public static class OrnekVeriOlusturucu
{
    public static void Olustur(Banka banka)
    {
        var ayse = banka.MusteriEkle("Ayşe Yılmaz", "12345678901");
        var mehmet = banka.MusteriEkle("Mehmet Demir", "23456789012");

        banka.HesapAc(ayse.Id, HesapTuru.Vadesiz, 5000, ekHesapLimiti: 1000);
        banka.HesapAc(ayse.Id, HesapTuru.Birikim, 12000, faizOrani: 0.02m);
        banka.HesapAc(mehmet.Id, HesapTuru.Ogrenci, 2500, okul: "Örnek Üniversitesi");
    }
}
