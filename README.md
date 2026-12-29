# Banka ve Hesap Yönetim Sistemi

## Konu

.NET 8 ile geliştirilmiş, müşterileri ve farklı türde banka hesaplarını yöneten C# konsol uygulaması.

## Gereksinimler

- .NET 8 SDK veya üzeri
- Git (GitHub teslimi için)

## Çalıştırma

Proje klasöründe terminal açıp şu komutları çalıştırın:

```powershell
dotnet run
```

Her işlemden sonra Enter tuşuna basarak menüye dönebilirsiniz. Programı kapatmak için menüden `0` seçip Enter'a basın.

## Özellikler

- Müşteri ekleme ve ad, TC kimlik numarası, hesap numarası veya ID ile arama
- Vadesiz, birikim ve öğrenci hesabı açma
- Para yatırma ve hesap türüne göre limitli para çekme
- Hesap kapatma ve aktif birikim hesaplarına aylık faiz ekleme
- Müşteri bazında hesap sayısı ve toplam bakiye raporu
- Açılışta örnek müşteriler ve hesaplar oluşturma

## Sınıflar

- `Hesap`: Ortak özellikleri, bakiye kapsüllemesini ve para işlemlerini yöneten soyut sınıf.
- `VadesizHesap`, `BirikimHesabi`, `OgrenciHesabi`: Hesap türlerine özgü çekim limitlerini uygular.
- `Musteri`: Müşteri bilgilerini ve hesap listesini tutar.
- `Banka`: Müşteri ve hesap ekleme, arama, para işlemleri ve rapor kurallarını yönetir.
- `IAranabilir`: Müşteri ve hesapların ortak arama sözleşmesi.
- `GecersizIslemException`: İş kurallarına aykırı işlemleri bildirir.

Birikim hesaplarında faiz oranı aylık yüzde olarak girilir; örneğin `%2` için `2` yazılır.

## Grup üyeleri ve katkılar

Bu bölümü teslim etmeden önce grup üyelerinin adını, numarasını, GitHub kullanıcı adını ve yaptığı işleri ekleyin:

| Ad Soyad | Öğrenci No | GitHub Kullanıcı Adı | Katkı |
| --- | --- | --- | --- |
| İbrahim Eren Uyar | [Öğrenci numaranızı ekleyin] | ibrahimerenuyar-0 | Banka ve hesap yönetim uygulaması |

Her grup üyesi kendi GitHub hesabını ve kimliğini kullanarak anlamlı commit'ler yapmalıdır. GitHub depo bağlantısını ve grup katkılarını teslimden önce bu README'ye ekleyin.
