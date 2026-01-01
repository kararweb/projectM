# Faz-21 – Canlı Demo Kurulumu ve Test Senaryoları

Bu Faz, uygulamanın örnek veri ile canlı olarak kurulmasını ve test senaryolarının uygulanmasını kapsar. Amaç, kullanıcılar ve proje ekibinin sistemi üretim öncesinde deneyimlemesini sağlamaktır.

## 1. Canlı Demo Kurulumu

### a. Gerekli Ortam
- **İşletim Sistemi**: Windows 10/11 veya Windows Server 2019+
- **Database**: PostgreSQL 15+
- **Desktop Client**: C# WPF uygulama (latest build)
- **Web API**: IIS veya Kestrel üzerinde çalıştırılmış
- **Mobil İstemci**: Emulator veya test cihazları (Xamarin/MAUI)
- **Lisanslama**: Demo lisansı oluşturulmuş

### b. Adımlar
1. PostgreSQL DB kurulumu ve demo veri import
2. Desktop client kurulumu ve API bağlantısı yapılandırması
3. Web API servisi başlatma ve test endpoint doğrulama
4. Mobil istemci kurulum ve senkronizasyon testi
5. Demo kullanıcılar için rol ve yetki atamaları
6. Dashboard ve KPI veri akışının doğrulanması
7. Raporların PDF/Excel çıktılarının kontrol edilmesi

## 2. Test Senaryoları

### a. Giriş ve Yetkilendirme
- Admin ve normal kullanıcı login testi
- Rol bazlı erişim testi

### b. CRUD İşlemleri
- Cari, Stok, Fatura, Çek, Senet, Kasa, Banka ve Satış CRUD testleri

### c. Raporlama ve PDF/Excel Çıktısı
- Mizan, Bilanço, Gelir Tablosu raporları
- PDF ve Excel export testleri

### d. Dashboard ve KPI
- Gelir-gider trendleri, KPI değerlerinin doğrulanması
- Grafiklerin gerçek zamanlı güncellenmesi

### e. Offline ve Sync Testi
- Offline veri girişi ve central DB senkronizasyonu
- Conflict çözümü ve veri bütünlüğü kontrolü

### f. Mobil İstemci Testi
- Veri senkronizasyonu ve bildirimlerin doğrulanması
- API endpoint testleri

### g. Logging ve Monitoring Testi
- Hata, uyarı ve bilgi loglarının kontrolü
- Audit log doğrulama
- Monitoring servislerinin çalıştığının teyidi

## 3. Sonuç ve Geri Bildirim
- Test sonuçları kaydedilir ve eksiklikler not edilir
- Kullanıcı deneyimi geri bildirimleri alınır
- Gereken düzeltmeler yapılır ve tekrar test edilir

Bu Faz ile uygulama, canlı demo ortamında **tam olarak test edilmiş ve üretim öncesi hazır** hale gelir.

