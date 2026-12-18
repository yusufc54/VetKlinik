# Veteriner Kliniği Randevu ve Hasta Takip Sistemi (VetKlinik)

- **Öğrenci No:** G211210375
- **Ad Soyad:** Yusuf Alperen Çakırbaş
- **Ders Grubu:** 2A
- **GitHub:** [https://github.com/yusufc54/VetKlinik](https://github.com/yusufc54/VetKlinik)

## Proje Hakkında
VetKlinik; **ASP.NET Core MVC (.NET 10 LTS)**, **Entity Framework Core**, **SQLite** ve **ASP.NET Core Identity** kullanılarak geliştirilmiş bir Veteriner Kliniği Randevu ve Hasta Takip Sistemi'dir. Hizmet ve hekim yönetimi, evcil hayvanların aşı ve muayene kayıtları, rol bazlı yetkilendirme (`Admin`, `Veteriner`, `Uye`), LINQ tabanlı **REST API** ve ortak servis katmanı üzerinden çalışan **MCP (Model Context Protocol)** sunucusu içerir.

## Mimari ve Temel Özellikler
- **Rol Bazlı Yetkilendirme ve IDOR Koruması:** `Admin` (`g211210375@sakarya.edu.tr` / `sau`), `Veteriner` ve `Uye` rolleri bulunur. Üyeler yalnızca kendi hayvanlarını ve randevularını yönetir; veterinerler kendi randevularını onaylar/reddeder ve muayene notu girer.
- **Randevu ve Çakışma Kontrolü:** Hizmet süresi ve veteriner mesai saatleri dikkate alınarak çakışma kontrolü yapılır; yeni randevular `Bekliyor` durumunda oluşur.
- **Ortak Servis Katmanı:** MVC controller'ları, `KlinikApiController` ve `KlinikMcpAraclari` iş kuralları için `KlinikServisi` üzerinden çalışır.
- **MCP Yetkilendirmesi:** `/mcp` ucu `X-API-KEY` ve oturum veya `X-USER-EMAIL` başlığı ile korunur.

## Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    AspNetUsers ||--o{ Pet : "SahipId (1-N)"
    Pet ||--o{ AsiKaydi : "PetId (1-N, Cascade)"
    Pet ||--o{ Randevu : "PetId (1-N, Cascade)"
    Hizmet ||--o{ Randevu : "HizmetId (1-N, Restrict)"
    Veteriner ||--o{ Randevu : "VeterinerId (1-N, Restrict)"
    Veteriner }o--o{ Hizmet : "VeterinerHizmetler (N-N)"
    AspNetUsers ||--o| Veteriner : "KullaniciId (Opsiyonel)"

    Pet {
        int Id PK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
        string SahipId FK
    }

    AsiKaydi {
        int Id PK
        int PetId FK
        string AsiAdi
        datetime UygulamaTarihi
        datetime SonrakiTarih
    }

    Hizmet {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }

    Veteriner {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        timespan BaslangicSaati
        timespan BitisSaati
        string KullaniciId FK
    }

    Randevu {
        int Id PK
        int PetId FK
        int HizmetId FK
        int VeterinerId FK
        datetime RandevuTarihi
        int SureDakika
        decimal Ucret
        int Durum
        string MuayeneNotu
    }
```

## REST API Uçları ve Örnek İstek / Cevap
Base route: `/api/klinik`

| Metot | Uç | Açıklama | Durum Kodları |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/klinik/veterinerler` | Tüm veterinerleri DTO olarak listeler | `200` |
| `GET` | `/api/klinik/uygun-hekimler?hizmetId=1&tarih=2026-12-20` | Seçilen hizmet ve tarih için uygun hekim ve boş saatleri döner | `200`, `400`, `404` |
| `GET` | `/api/klinik/pet/{petId}/asilar` | Evcil hayvanın geçmiş ve yaklaşan aşı raporunu döner | `200`, `400`, `404` |
| `GET` | `/api/klinik/rapor/ciro` | Hizmet türüne göre randevu sayısı ve ciro raporunu döner | `200` |

Örnek istek:
```http
GET /api/klinik/pet/1/asilar HTTP/1.1
Host: localhost:7171
```

Örnek cevap (`200 OK`):
```json
{
  "petId": 1,
  "petAdi": "Pamuk",
  "tur": "Kedi",
  "gecmisAsilar": [
    {
      "id": 3,
      "asiAdi": "Kuduz Aşısı",
      "uygulamaTarihi": "2026-12-17T00:00:00",
      "sonrakiTarih": "2026-12-20T00:00:00",
      "yaklasiyorMu": true
    }
  ],
  "yaklasanAsilar": []
}
```

## MCP Sunucusu ve Araçlar
- **Uç:** `https://localhost:7171/mcp` (Streamable HTTP)
- **Başlıklar:** `X-API-KEY` ve `X-USER-EMAIL` (veya aktif oturum)
- **Araçlar:** `uygun_saatler(hizmetId, tarih)`, `asi_takvimi(hayvanAdi)`, `randevu_olustur(petId, hizmetId, veterinerId, tarihSaat)`

## Çalıştırma ve Yapılandırma
```bash
dotnet user-secrets set "McpApiKey" "<gizli-anahtar>"
dotnet restore
dotnet run
```

## Ekran Görüntüleri
- **Ana Sayfa (`localhost:7171`):**
  ![Ana Sayfa](docs/ana-sayfa.jpg)
- **Hizmetler Listesi (`localhost:7171/Hizmet`):**
  ![Hizmetler](docs/hizmetler.jpg)
- **Veteriner Hekimler (`localhost:7171/Veteriner`):**
  ![Veteriner Hekimler](docs/hekimler.jpg)
- **Admin Paneli (`localhost:7171/Admin`):**
  ![Admin Paneli](docs/admin-paneli.jpg)
- **MCP Inspector — `asi_takvimi` Çağrısı:**
  ![MCP Asi Takvimi](docs/mcp-asi-takvimi.png)