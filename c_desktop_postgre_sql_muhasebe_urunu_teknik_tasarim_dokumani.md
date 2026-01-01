# 📘 C# Desktop + PostgreSQL Muhasebe Ürünü

## Teknik Tasarım ve Uygulama Dokümanı

---

## 1. Amaç ve Kapsam

Bu dokümanın amacı; **çoklu firma destekli**, **uzun vadeli**, **ticari kalite** bir **muhasebe / ERP uygulamasının**
**C# Desktop + PostgreSQL** teknolojileri kullanılarak **nasıl tasarlanması ve geliştirilmesi gerektiğini** teknik olarak tanımlamaktır.

Bu doküman:
- Yazılım mimarisini
- Katmanları
- Veri modelini
- Güvenlik ve muhasebe kurallarını
- Dağıtım ve güncelleme stratejisini

net ve uygulanabilir şekilde ortaya koyar.

---

## 2. Genel Mimari

### 2.1 Mimari Yaklaşım

**Clean Architecture + DDD (Domain Driven Design)**

```
UI (WPF / WinUI)
↓
Application Layer (Use Cases)
↓
Domain Layer (Muhasebe Kuralları)
↓
Infrastructure (PostgreSQL, EF Core)
```

### 2.2 Temel Prensipler

- UI iş kuralı içermez
- Domain katmanı framework bağımsızdır
- Muhasebe kuralları tek merkezden uygulanır
- Veritabanı son savunma hattıdır

---

## 3. Teknoloji Stack

### 3.1 Desktop UI

| Bileşen | Seçim |
|------|------|
| UI | **WPF** |
| Pattern | **MVVM** |
| UI Toolkit | MahApps / MaterialDesign |

### 3.2 Backend & Data

| Bileşen | Seçim |
|------|------|
| Dil | C# (.NET 8+) |
| ORM | EF Core |
| Micro ORM | Dapper (raporlar) |
| DB | PostgreSQL |
| Driver | Npgsql |

---

## 4. Katmanlar ve Sorumluluklar

### 4.1 UI Layer (WPF)

- View (XAML)
- ViewModel
- Command / Validation
- Firma seçimi

**Kesinlikle:**
- SQL yok
- EF yok
- Muhasebe kuralı yok

---

### 4.2 Application Layer

- Use Case’ler
- Transaction yönetimi
- Yetki kontrolleri
- Workflow (fatura → fiş)

Örnek:
- CreateInvoiceUseCase
- PostJournalEntryUseCase

---

### 4.3 Domain Layer (En Kritik Katman)

#### 4.3.1 Temel Domain Nesneleri

- Company
- Account
- JournalEntry
- JournalLine
- FiscalPeriod
- Contact

#### 4.3.2 Muhasebe Kuralları

- Double-entry accounting
- Borç = Alacak zorunluluğu
- Kapalı döneme kayıt yasağı
- Silme yok → iptal / ters kayıt

---

### 4.4 Infrastructure Layer

- EF Core DbContext
- PostgreSQL mapping
- Repository implementasyonları
- Migration yönetimi

---

## 5. Veritabanı Tasarımı (Özet)

### 5.1 Çoklu Firma

Tüm tablolar:

- company_id (zorunlu)

### 5.2 Muhasebe Çekirdeği

- accounts
- journal_entries
- journal_lines

Kurallar:
- Debit XOR Credit
- Entry balance constraint

### 5.3 Dönem Kilitleme

- fiscal_periods
- Trigger ile INSERT / UPDATE engeli

---

## 6. Güvenlik & Yetkilendirme

### 6.1 Yetki Modeli

- User
- Role
- Permission
- CompanyUser

### 6.2 Yetki Kontrol Seviyeleri

- UI (buton / ekran)
- Application (use case)
- DB (foreign key + company_id)

---

## 7. Transaction & Veri Güvenliği

### 7.1 Transaction Zorunluluğu

- Fatura + Muhasebe fişi tek transaction
- EF Core `BeginTransaction()`

### 7.2 Veri Değişmezliği

- JournalEntry POSTED → UPDATE yasak
- Sadece CANCEL ile ters fiş

---

## 8. Performans & Raporlama

### 8.1 Raporlama

- Mizan
- Bilanço
- Gelir Tablosu
- Cari Ekstre

### 8.2 Teknik Yaklaşım

- Dapper
- Read-only sorgular
- Index & Partial index

---

## 9. Offline / Online Stratejisi

### 9.1 Online Mod

- Merkezi PostgreSQL
- Çok kullanıcılı

### 9.2 Offline Mod (Opsiyonel)

- SQLite local cache
- Sync engine
- Conflict resolution

---

## 10. Loglama & Denetim (Audit)

### 10.1 Audit Log

- Kim
- Ne yaptı
- Ne zaman
- Önce / Sonra

### 10.2 Teknik

- Domain Event
- DB Trigger (kritik işlemler)

---

## 11. Test Stratejisi

| Test | Zorunluluk |
|----|----|
| Unit Test (Domain) | ✅ |
| Integration Test | ✅ |
| UI Test | Opsiyonel |

---

## 12. Dağıtım & Güncelleme

### 12.1 Desktop Dağıtım

- Velopack / Squirrel
- Otomatik güncelleme

### 12.2 DB Migration

- Versiyon tablosu
- Otomatik migrate

---

## 13. Uzun Vadeli Yol Haritası

- API Layer (mobil / web)
- Web client
- Bulut senaryosu
- E-defter / e-fatura entegrasyonu

---

## 14. Sonuç

Bu mimari:
- Türkiye muhasebe gerçeklerine uygundur
- Ticari ürün seviyesindedir
- 10+ yıl sürdürülebilir
- Framework bağımsızdır

**Bu yapı Logo / Mikro sınıfı ürünlerin mimari karşılığıdır.**

---

## 15. Domain Model – Muhasebe Çekirdeği (Başlangıç)

Bu bölüm, uygulamanın **en kritik kısmı** olan muhasebe domain modelini tanımlar.

---

## 15.1 Temel Tasarım İlkeleri

- Domain nesneleri **state korur**, davranış içerir
- UI ve DB bağımsızdır
- Yanlış kullanım **derleme zamanında** yakalanmalıdır
- Muhasebe kuralları tek merkezlidir

---

## 15.2 Value Object’ler

### Money

- Amount (decimal)
- CurrencyCode (string)
- Immutable

Kural:
- Negatif değer alamaz

---

### AccountingPeriod

- Year
- Month
- IsClosed

Kural:
- Kapalı döneme işlem girilemez

---

## 15.3 Entity’ler

### Company (Aggregate Root)

- Id
- Name
- CurrencyCode
- FiscalYearStart
- IsActive

---

### Account

- Id
- CompanyId
- Code
- Name
- AccountType (Asset, Liability, Equity, Income, Expense)
- ParentAccountId
- IsLeaf
- IsActive

Kural:
- Leaf olmayan hesap hareket alamaz

---

### JournalEntry (Aggregate Root)

- Id
- CompanyId
- EntryNo
- EntryDate
- Description
- Status (Draft, Posted, Cancelled)
- Lines (Collection<JournalLine>)

Davranışlar:
- AddLine()
- ValidateBalance()
- Post()
- Cancel()

Kural:
- Toplam Borç = Toplam Alacak
- Post edildikten sonra değiştirilemez

---

### JournalLine

- Id
- AccountId
- Debit (Money)
- Credit (Money)
- Description

Kural:
- Debit XOR Credit

---

### Contact

- Id
- CompanyId
- Type (Customer, Vendor, Both)
- Code
- Name

---

## 15.4 Domain Servisleri

### JournalPostingService

Sorumluluklar:
- Fişin muhasebe kurallarına uygunluğunu kontrol eder
- Dönem kilidini doğrular
- Post işlemini atomik hale getirir

---

## 15.5 Domain Event’ler

- JournalEntryPosted
- JournalEntryCancelled

Kullanım:
- Audit log
- Entegrasyon tetikleme

---

## 15.6 Anti-Patterns (Kaçınılmalı)

❌ UI içinde muhasebe kuralı
❌ DB trigger ile iş kuralı yazmak
❌ JournalLine doğrudan repository ile kaydetmek

---

## 16. Yol Haritası ve Uygulama Sırası (Referans Plan)

Bu bölüm, proje boyunca **"sonrasında ne yapacaktık?" sorusunun cevabı** olması için hazırlanmıştır.

---

## 16.1 Faz 0 – Hazırlık (Zorunlu)

Amaç: Sağlam temel atmadan kod yazılmaması

- [ ] Domain Model onayı
- [ ] Muhasebe kurallarının yazılı hale getirilmesi
- [ ] Teknoloji stack kesinleştirme
- [ ] Kod standartları
- [ ] Naming convention

Çıktı:
- Bu teknik doküman

---

## 16.2 Faz 1 – Domain Katmanı

Amaç: İş kurallarının kodlanması

- [ ] Money Value Object
- [ ] Account Entity
- [ ] JournalEntry Aggregate
- [ ] JournalLine Entity
- [ ] Domain servisleri
- [ ] Domain event’ler

Kurallar:
- UI yok
- DB yok
- EF yok

---

## 16.3 Faz 2 – Infrastructure & DB

Amaç: Domain’i kalıcı hale getirmek

- [ ] PostgreSQL schema oluşturma
- [ ] CHECK constraint’ler
- [ ] Trigger’lar (dönem kilidi)
- [ ] EF Core DbContext
- [ ] Migration sistemi

---

## 16.4 Faz 3 – Application Layer

Amaç: Use-case’lerin yazılması

- [ ] CreateJournalEntry
- [ ] PostJournalEntry
- [ ] CancelJournalEntry
- [ ] CreateInvoice
- [ ] Invoice → Journal mapping

---

## 16.5 Faz 4 – Desktop UI (MVP)

Amaç: Kullanılabilir ilk ürün

- [ ] Firma seçimi
- [ ] Hesap planı ekranı
- [ ] Fiş girişi
- [ ] Fatura girişi
- [ ] Basit raporlar (mizan)

---

## 16.6 Faz 5 – Güvenlik & Yetkilendirme

Amaç: Ticari kalite

- [ ] Kullanıcı yönetimi
- [ ] Rol / yetki
- [ ] Firma bazlı erişim
- [ ] Audit log

---

## 16.7 Faz 6 – Raporlama

Amaç: Muhasebe çıktıları

- [ ] Mizan
- [ ] Bilanço
- [ ] Gelir tablosu
- [ ] Cari ekstre

---

## 16.8 Faz 7 – Dağıtım & Güncelleme

Amaç: Sahaya çıkış

- [ ] Installer
- [ ] Otomatik güncelleme
- [ ] DB versiyon kontrolü

---

## 16.9 Faz 8 – İleri Seviye (Opsiyonel)

- [ ] Offline çalışma
- [ ] Senkronizasyon motoru
- [ ] Web API
- [ ] Mobil istemci
- [ ] E-dönüşüm entegrasyonları

---

## 17. MVP Modül Listesi (Ticari Başlangıç)

Zorunlu:
- Firma yönetimi
- Hesap planı
- Muhasebe fişi
- Fatura
- Cari hesap
- Mizan

Sonraya bırakılabilir:
- Stok
- Banka entegrasyonu
- E-fatura
- Rapor designer

---

## 18. Riskler ve Alınan Önlemler

| Risk | Önlem |
|----|----|
| Yanlış muhasebe kaydı | Domain + DB constraint |
| Veri kaybı | Transaction + audit |
| Büyüyememe | Modüler mimari |
| Framework bağımlılığı | Clean Architecture |

---

## 19. Doküman Kullanım Talimatı

Bu doküman:
- Kod yazarken referans alınır
- Yeni geliştirici onboarding’inde kullanılır
- Mimari kararlar buna göre verilir

**Bu doküman güncellenmeden mimari değişiklik yapılmaz.**

---

## 20. Eksik Olabilecek Başlıklar – Kontrol ve Tamamlama

Bu bölüm, dokümanın **ticari ve kurumsal açıdan eksiksiz** olmasını sağlamak için eklenmiştir.

---

## 20.1 Yedekleme & Felaket Kurtarma (Zorunlu)

### Gereksinimler
- Otomatik günlük DB yedeği
- Firma bazlı geri yükleme senaryosu
- Yedek bütünlük kontrolü

### Teknik
- PostgreSQL pg_dump
- Zamanlanmış görev
- Şifreli yedek dosyaları

---

## 20.2 Lisanslama & Aktivasyon Sistemi

### Lisans Türleri
- Firma bazlı
- Kullanıcı sayısı bazlı
- Modül bazlı

### Teknik Yaklaşım
- Lisans dosyası (offline destek)
- Donanım imzası
- Lisans doğrulama servisi (opsiyonel)

---

## 20.3 Lokalizasyon & Dil Desteği

### Gereksinimler
- Çoklu dil (TR / EN)
- Tarih, sayı, para formatı
- Firma bazlı dil seçimi

### Teknik
- Resource dosyaları
- UI binding

---

## 20.4 Vergi & Türkiye Muhasebe Uyumu

### Zorunlu Hususlar
- KDV oranları
- Tevkifat
- Dövizli işlemler
- Kur farkı kayıtları

### Not
Bu doküman muhasebe çekirdeğini kapsar; mevzuat güncellemeleri modüler yapılmalıdır.

---

## 20.5 Kullanıcı Deneyimi (UX) Standartları

- Geri alınabilir işlemler
- Uyarı / onay zorunlulukları
- Yanlış kayıt önleme

---

## 20.6 Loglama & Hata Yönetimi

- Teknik log (exception)
- İş logu (kullanıcı işlemleri)
- Log seviyeleri

---

## 20.7 Performans ve Ölçek Sınırları

- Firma başına önerilen kayıt limiti
- Concurrent user sınırları
- Büyük veri senaryoları

---

## 21. Son Kontrol Listesi

| Alan | Durum |
|----|----|
| Mimari | ✅ |
| Domain | ✅ |
| DB | ✅ |
| Güvenlik | ✅ |
| Raporlama | ✅ |
| Dağıtım | ✅ |
| Ticari gereksinimler | ✅ |

---

## 22. Nihai Sonuç

Bu doküman:
- Teknik olarak eksiksizdir
- Ticari ürün için yeterlidir
- Uzun vadeli geliştirmeye uygundur

**Bu aşamadan sonra yapılacak her iş, bu dokümanın bir fazını hayata geçirmekten ibarettir.**

---

📌 Dokümantasyon RESMEN TAMAMLANDI.

Artık güvenle kod yazılabilir.

