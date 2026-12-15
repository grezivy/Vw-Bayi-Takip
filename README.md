<img width="974" height="640" alt="image" src="https://github.com/user-attachments/assets/1b61c69d-73f2-485d-bd7c-3010c371215b" />
# 🚗 Volkswagen Bayi Stok ve Müşteri Sıra Takip Sistemi

C# Windows Forms, Entity Framework Core ve MS SQL Server kullanılarak geliştirilmiş; Volkswagen yetkili bayilerindeki sıfır araç stok durumlarını görüntüleyen ve stokta bulunmayan veya talep gören modeller için müşteri bekleme sırasını yöneten masaüstü otomasyon uygulamasıdır.

## ✨ Özellikler

* **Dinamik Model ve Donanım Filtreleme:** İlişkili `ListBox` kontrolleri aracılığıyla Volkswagen modellerini (Polo, Golf, T-Roc, Taigo, Tiguan, Passat, Touareg, Caddy) ve her modele ait donanım paketlerini (Impression, Life, Style, Business, Elegance, R-Line) anlık listeleme.
* **Canlı Stok Takibi:** Seçilen model ve donanım paketine ait güncel bayi stok adedini anlık görüntüleme ve stok durumuna göre bilgilendirme.
* **Müşteri Sıra Yönetimi (`DataGridView`):** Seçili araç donanımı için sıra bekleyen müşterileri kayıt tarihine (ilk gelen ilk sırada) göre listeleme.
* **CRUD İşlemleri:** Seçili araca yeni müşteri ekleme ve sıradan müşteri çıkarma işlemlerini veritabanı ile senkronize şekilde gerçekleştirme.

## 🛠️ Kullanılan Teknolojiler

* **Dil & Arayüz:** C#, .NET Windows Forms
* **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
* **Veritabanı:** MS SQL Server / LocalDB (`(localdb)\MSSQLLocalDB`)

## 🗄️ Veritabanı Mimarisi

Proje Code-First yaklaşımıyla iki ana tablo üzerinden ilişkisel olarak çalışmaktadır:

1. **`AracStoklar` (`AracStok.cs`):** Araç modellerini, donanım paketlerini ve mevcut stok adetlerini tutar (`AracID`, `ModelAdi`, `Donanim`, `StokAdedi`).
2. **`Musteriler` (`Musteri.cs`):** Araçlar için sırada bekleyen müşteri bilgilerini `AracID` yabancı anahtarı (Foreign Key) ile ilişkilendirerek saklar (`MusteriID`, `AracID`, `AdSoyad`, `Telefon`, `KayitTarihi`).

## 🚀 Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

1. **Repoyu Klonlayın:**
   ```bash
   git clone [https://github.com/kullanici-adiniz/VwBayiStokTakip.git](https://github.com/kullanici-adiniz/VwBayiStokTakip.git)****
