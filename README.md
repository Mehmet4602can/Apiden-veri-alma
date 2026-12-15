# DataScan: API'den Veri Çekip Veritabanına Kaydetme

Harici bir REST API'den gönderi (post) ve yorum verilerini çekip SQL Server'a kaydeden ve listeleyen bir ASP.NET Core MVC uygulaması.

## Özellikler

- `HttpClient` ile JSON veri çekme
- `System.Text.Json` ile modele dönüştürme
- Daha önce kaydedilmiş kayıtları atlayarak EF Core ile veritabanına yazma
- Gönderi ve yorumları listeleme

## Teknolojiler

.NET 8 · ASP.NET Core MVC · Entity Framework Core (SQL Server)

## Çalıştırma

1. Depoyu klonla: `git clone https://github.com/Mehmet4602can/Apiden-veri-alma.git`
2. `DataScan.sln` dosyasını Visual Studio ile aç (ya da proje klasöründe `dotnet run`).
3. `DataScan/appsettings.json` içindeki `DefaultConnection` değerini kendi SQL Server adresine göre düzenle.
4. `dotnet ef database update` ile veritabanını oluştur.
