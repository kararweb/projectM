# Faz-22 – Canlı Üretime Geçiş ve Kullanıcı Onboarding Planı

Bu Faz, uygulamanın canlı üretim ortamına alınması ve kullanıcıların sisteme adaptasyon sürecini kapsar.

## 1. Canlı Üretime Geçiş Adımları

### a. Ön Hazırlık
- Son DB yedeği alınır
- Üretim ortamı konfigürasyonu gözden geçirilir
- Lisans ve yetki bilgileri kontrol edilir
- Installer ve update paketleri hazır
- Monitoring ve logging servisleri aktif hâle getirilir

### b. Deploy Süreci
1. Installer veya update paketinin kurulumu yapılır
2. Database migration ve gerekli seedler uygulanır
3. Desktop client ve Web API servisleri başlatılır
4. Mobil istemci senkronizasyon testleri yapılır
5. Sistemin health check ve monitoring doğrulaması

### c. Canlı Test ve Onay
- Admin kullanıcı sistemi kontrol eder
- Kritik işlemler ve raporlar doğrulanır
- Dashboard ve KPI değerleri test edilir
- Son onay alınarak sistem resmi olarak canlıya geçer

## 2. Kullanıcı Onboarding Planı

### a. Eğitim ve Yönlendirme
- Kullanıcılara giriş ve temel işlemler gösterilir
- Online eğitim oturumları ve video materyalleri sağlanır
- Kullanıcı kılavuzları ve SSS’ler erişime açılır

### b. Rol ve Yetki Atamaları
- Her kullanıcıya uygun rol ve yetki atanır
- Özel modül erişimleri konfigüre edilir

### c. Destek ve Geri Bildirim
- Helpdesk ve canlı destek kanalları aktif hâle getirilir
- Kullanıcı deneyimi geri bildirimleri toplanır
- Acil durum ve rollback prosedürleri duyurulur

## 3. İzleme ve Stabilizasyon
- İlk 2 hafta yoğun izleme ve performans kontrolü
- Hata logları, offline sync ve API performansı takip edilir
- Kullanıcı raporları ve KPI doğrulama yapılır

Bu Faz ile uygulama **resmen üretim ortamına alınır, kullanıcılar sisteme adapte edilir ve sürekli izleme başlatılır**. Sistem canlı kullanım için eksiksiz bir şekilde hazır hâle gelir.

