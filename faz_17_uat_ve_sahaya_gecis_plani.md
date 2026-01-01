# Faz-17 – Kullanıcı Kabul Testleri (UAT) ve Sahaya Geçiş Planı

Bu Faz, uygulamanın sahaya geçiş öncesi tüm kritik testlerini ve kullanıcı kabulünü içerir. Amaç, sistemin üretim ortamına güvenle alınabilmesini sağlamaktır.

## 1. Kullanıcı Kabul Testleri (UAT)

### a. Test Senaryoları
- **Giriş ve Yetkilendirme**
  - Admin ve normal kullanıcı login testleri
  - Rol bazlı erişim kontrolleri
- **CRUD İşlemleri**
  - Cari, Stok, Fatura, Çek, Senet, Kasa, Banka, Satış modüllerinde CRUD testleri
- **Raporlama**
  - Mizan, Bilanço, Gelir Tablosu, Top 10 hesap raporları
  - PDF ve Excel çıktıları kontrolü
- **Offline ve Senkronizasyon**
  - Offline modda veri giriş ve central DB sync testleri
  - Conflict ve concurrency senaryoları
- **Web API ve Mobil İstemci**
  - API endpoint testleri
  - Mobil client veri senkronizasyonu
- **Dashboard ve KPI**
  - Gelir-gider trendi, KPI değerleri, grafik güncellemeleri
- **Lisanslama**
  - Lisans geçerliliği ve dosya doğrulama
- **Logging, Audit ve Monitoring**
  - Kullanıcı aksiyonlarının audit log’a kaydedildiği doğrulama
  - Monitoring servislerinin doğru çalıştığının testi

### b. Test Sonuçları
- Her senaryo için **Başarılı / Başarısız** sonucu kaydedilir
- Hata ve eksiklikler için **Issue Tracker** oluşturulur
- Tüm düzeltmeler yapıldıktan sonra tekrar test edilir

## 2. Sahaya Geçiş Planı

### a. Ön Hazırlık
- Son DB yedeği alınır
- Üretim ortamı konfigürasyonu gözden geçirilir
- Lisans ve yetki bilgileri kontrol edilir
- Gerekli installer ve güncelleme paketleri hazırlanır

### b. Deploy Süreci
- Installer veya update paketinin kurulumu yapılır
- DB migration uygulanır
- Servisler (Desktop, Web API, Mobil backend) başlatılır
- Sistemin health check ve monitoring servisleri doğrulanır

### c. Post-Deploy Kontrol
- Kullanıcılar tarafından login ve temel işlemler test edilir
- Raporlar, PDF/Excel çıktıları ve mobil bildirimler doğrulanır
- KPI ve dashboard değerlerinin doğruluğu kontrol edilir

### d. Onay ve Canlıya Alma
- UAT raporu ve tüm kontrol listeleri tamamlandığında, proje yönetimi onayı alınır
- Sistem canlı (production) ortamına geçirilir
- Sürekli destek ve monitoring başlatılır

## 3. Risk ve Acil Durum Planı
- DB yedeği ile rollback planı hazır
- Kritik hatalarda hızlı müdahale prosedürü belirlenmiş
- Kullanıcılar için iletişim ve destek kanalları hazır

