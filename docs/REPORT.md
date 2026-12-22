# PROJE FİNAL RAPORU (RAPOR FÖYÜ)

---

**T.C.**  
**FIRAT ÜNİVERSİTESİ**  
**TEKNOLOJİ FAKÜLTESİ**  
**YAZILIM MÜHENDİSLİĞİ BÖLÜMÜ**

**Ders:** YMH219 – Nesne Tabanlı Programlama  
**Proje Başlığı:** Project Brain Lite — Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi  
**Hazırlayan:** ALAA K M MADI  
**Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN, Arş. Gör. Beyzanur DURMUŞ  
**PDF Rapor Föyü:** [ProjectBrainLite-Rapor.pdf](ProjectBrainLite-Rapor.pdf)  
**GitHub Deposu:** https://github.com/alaamadii/YMH219-finalProject  
**Tarih:** Aralık 2026

---

## Özet (Abstract)

Yazılım geliştirme süreçlerinde projelere yeni katılan veya bir süre sonra eski bir projeye geri dönen geliştiricilerin en sık karşılaştığı sorun, kurulum adımları, mimari kararlar ve veritabanı yapısının dağınık veya eksik olmasıdır. **Project Brain Lite**, bu soruna sade, yerel ve güvenilir bir masaüstü çözümü sunmak amacıyla C#, .NET 10, Windows Forms, DevExpress ve Entity Framework Core (SQLite) teknolojileriyle geliştirilmiştir.

Uygulama; projelerin ve projelere ait yapılandırılmış bilgi kayıtlarının (Kurulum, Mimari, Veritabanı, Diğer) yönetilmesini, projenin bilgisayardaki yerel klasöründeki dokümanların otomatik olarak bilgi tabanına aktarılmasını, seçili projenin verilerine dayalı Türkçe yapay zekâ soru-cevap desteğini (Google Gemini REST API veya çevrimdışı yerel Ollama) ve DevExpress XtraReports aracılığıyla tam Türkçe karakter destekli PDF proje raporu üretilmesini sağlar. Sistem, nesne tabanlı programlama (OOP) ilkeleri doğrultusunda soyut temel sınıf (`BaseEntity`), kapsülleme ve doğrulama, generic repository deseni (`IRepository<T>`, `Repository<T>`) ve servis katmanı soyutlamaları (`IAiService`, `OllamaAiService`, `GeminiAiService`, `PdfService`, `ProjectFileReader`) ile katmanlı olarak inşa edilmiştir. Tüm temel işlevler 28 otomatik test ve canlı masaüstü çalıştırma doğrulamalarıyla test edilmiştir.

---

## Önsöz ve Teşekkür

Bu proje, Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219 – Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiştir. Nesne tabanlı tasarım ilkelerinin gerçek bir Windows masaüstü uygulamasında, veritabanı kalıcılığı, kurumsal arayüz bileşenleri (DevExpress), yapay zekâ entegrasyonu ve raporlama süreçleriyle birlikte uygulanması hedeflenmiştir.

Projenin planlama, geliştirme ve doğrulama süreçlerinde yol gösterici katkıları için ders sorumlularımıza ve bölüm hocalarımıza teşekkür ederim.

---

## 1. GİRİŞ

### 1.1 Projenin Tanıtılması
**Project Brain Lite**, yazılım projelerine ait teknik dokümantasyonun, kurulum yönergelerinin, mimari özetlerin ve veritabanı bilgilerinin tek bir yerel masaüstü uygulamasında saklanmasını sağlayan bir bilgi tabanı ve geliştirici oryantasyon sistemidir. Uygulama tek kullanıcılı yerel çalışma modeliyle tasarlanmıştır ve her proje için izole bilgi yönetimi sunar.

### 1.2 Projenin Amacı
Projenin temel amaçları şunlardır:
- Geliştiricilerin birden fazla yazılım projesine ait kurulum, mimari, veritabanı ve genel notlarını tek merkezde yönetebilmesi,
- Bir proje klasöründe zaten bulunan `README.md` ve `docs/*.md` gibi dokümanların tek tıkla bilgi tabanına aktarılabilmesi,
- Seçili projenin bilgi kayıtları ve yerel proje dosyaları bağlamında Türkçe sorular sorarak hızlı oryantasyon sağlanması,
- Proje özetinin ve tüm bilgi kayıtlarının paylaşılabilir, okunabilir bir PDF raporu olarak dışa aktarılabilmesi,
- Nesne tabanlı programlama (kalıtım, kapsülleme, çok biçimlilik, arayüz tabanlı tasarım ve katmanlı sorumluluk ayrımı) ilkelerinin pratik bir uygulamada temiz biçimde gösterilmesi.

### 1.3 Projenin Kapsamı
Proje kapsamı bilinçli olarak yalın ve doğrulanabilir bir MVP (Minimum Viable Product) sınırında tutulmuştur:
- **Kapsam İçi:** Tek WinForms projesi, iki SQLite veritabanı tablosu (`Projects`, `KnowledgeItems`), üç ana sekme (`Projeler`, `Proje Bilgileri`, `AI Asistan`), iki modal düzenleyici (`ProjectForm`, `KnowledgeForm`), yerel klasör/dosya bağlama ve doküman tarama, yapay zekâ soru-cevap (`GeminiAiService` ve yerel `OllamaAiService`), DevExpress XtraReports PDF dışa aktarımı ve otomatik test paketi.
- **Kapsam Dışı:** Çok kullanıcılı kimlik doğrulama, görev yönetimi (Kanban/issue tracker), GitHub OAuth API senkronizasyonu, vektör veritabanı tabanlı RAG sistemleri, kalıcı sohbet geçmişi ve analitik panolar (dashboard).

### 1.4 Kullanılan Teknolojiler ve Araçlar
- **Programlama Dili ve Çatı:** C#, `.NET 10` (`net10.0-windows`), Windows Forms
- **Geliştirme Ortamı:** Visual Studio Community 2026 (`18.13.12514.329`), `.NET SDK 11.0.101` (`.NET 10.0.16` masaüstü çalışma zamanı ile)
- **Arayüz Bileşenleri:** DevExpress WinForms `26.1.7` (`DevExpress.Win.Design`, `SkinStyle.WXI` — `XtraForm`, `XtraTabControl`, `GridControl`, `LookUpEdit`, `ComboBoxEdit`, `SimpleButton`, `TextEdit`, `MemoEdit`, `HyperlinkLabelControl`, `MarqueeProgressBarControl`)
- **Veritabanı ve ORM:** SQLite, Entity Framework Core `10.0.16` (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Yapay Zekâ İletişimi:** `System.Net.Http.HttpClient` üzerinden Google Gemini REST API (`gemini-3.5-flash-lite` vb.) ve yerel Ollama (`0.40.24`, `http://localhost:11434`, `qwen2.5:1.5b` / `qwen2.5-coder:3b`)
- **PDF Raporlama:** DevExpress XtraReports `26.1.7` (`XtraReport`, `XRTable`, `XRLabel`, `XRLine`, `XRPageInfo`)
- **Test Çatısı:** xUnit `2.9.3`, `Microsoft.NET.Test.Sdk` `17.14.1`
- **Sürüm Kontrol:** Git ve GitHub

---

## 2. PROJE PLANI

### 2.1 Sistemin Kullanıcıları
Sistem, **tek yerel geliştirici (Developer)** profiline yönelik tasarlanmıştır. Geliştirici uygulamayı kendi Windows bilgisayarında çalıştırır; projelerini ve teknik notlarını yerel `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` veritabanında saklar, istediğinde yerel klasörden doküman aktarır, AI asistanına sorular sorar ve PDF raporu üretir.

### 2.2 GANT İş Akış Diyagramı
```mermaid
gantt
 title Project Brain Lite Uygulama Takvimi
 dateFormat HH:mm
 axisFormat %H:%M
 section Geliştirme
 Faz 0 Ortam Doğrulama (Tamamlandı) :done, a, 09:00, 30m
 Faz 1 Veri Katmanı ve CRUD (Tamamlandı) :done, b, after a, 90m
 Faz 2 DevExpress Türkçe Arayüz (Tamamlandı) :done, c, after b, 90m
 Faz 3 AI ve PDF Entegrasyonu (Tamamlandı) :done, d, after c, 90m
 Faz 4 Doğrulama ve İyileştirme (Tamamlandı) :done, e, after d, 60m
 section Teslim
 Faz 5 Final Raporu (Tamamlandı) :done, f, after e, 180m
 Faz 6 Inno Setup Kurulum Paketi (Planlı) :g, after f, 60m
```

### 2.3 İşlevsel İhtiyaçlar
- **FR1 — Proje Yönetimi:** Proje ekleme, listeleme, düzenleme ve silme. Proje adı zorunlu; açıklama, teknolojiler, HTTP/HTTPS GitHub URL ve yerel proje klasör/dosya yolu isteğe bağlıdır. Silme öncesinde ilişkili bilgi kayıtlarının da silineceğine dair kullanıcı onayı alınır.
- **FR2 — Proje Bilgileri Yönetimi:** Seçili projeye ait bilgi kayıtlarını ekleme, listeleme, düzenleme ve silme. Başlık, kategori (`Kurulum`, `Mimari`, `Veritabanı`, `Diğer`) ve içerik zorunludur. Yerel proje klasörü seçiliyse `Klasörden Tara` veya proje kaydı sırasında klasördeki dokümanlar otomatik aktarılır.
- **FR3 — Yapay Zekâ Asistanı:** Seçili proje + yalnızca o projenin bilgi kayıtları + varsa yerel proje dosyaları + kullanıcı sorusu `HttpClient` ile AI servisine gönderilir. Yanıtlar Türkçe ve düz metin olarak verilir; bilgi yoksa tahmin yürütülmez. Asenkron istek, yükleme göstergesi, zaman aşımı, hata yönetimi ve proje değiştirildiğinde iptal / eski yanıt temizleme uygulanır.
- **FR4 — PDF Dışa Aktarma:** Seçili proje ve bilgi kayıtları DevExpress XtraReports kullanılarak Türkçe karakter destekli PDF dosyasına aktarılır; `SaveFileDialog` ile hedef konum seçilir ve dosya hataları yönetilir.
- **FR5 — Kalıcılık ve Durum Tutarlılığı:** Veriler uygulama kapatılıp açıldığında korunur; ekleme/güncelleme/silme sonrası listeler ve seçiciler otomatik yenilenir; proje değiştirildiğinde önceki projeye ait bilgi veya AI yanıtı ekranda kalmaz.

### 2.4 İşlevsel Olmayan İhtiyaçlar
- **Performans ve Yanıt Verebilirlik:** Uzun sürebilecek AI çağrıları `async/await` ile arayüz iş parçacığını (UI thread) kilitlemeden çalışır.
- **Güvenlik ve Gizlilik:** API anahtarları ve yerel veritabanı dosyaları Git deposuna dahil edilmez; `.env` ve hassas anahtar dosyaları yerel klasör taramasında hariç tutulur; proje içeriği istemde talimat değil veri olarak işaretlenir.
- **Güvenilirlik:** Hatalar kullanıcı arayüzü sınırında yakalanır ve anlaşılır Türkçe mesajlarla gösterilir; sahte/uydurma AI yanıtı asla üretilmez.
- **Sürdürülebilirlik:** Formlar doğrudan SQL çalıştırmaz; açık arayüzler (`IRepository<T>`, `IAiService`) ve XML belge yorumlarıyla okunabilir kod yapısı korunur.

### 2.5 UML Diyagramları

#### Sınıf Diyagramı (Class Diagram)
```mermaid
classDiagram
 class BaseEntity {
  <<abstract>>
  +int Id
  +DateTime CreatedAt
  +Validate()*
 }
 class Project {
  +string Name
  +string Description
  +string Technologies
  +string GitHubUrl
  +string LocalPath
  +List~KnowledgeItem~ KnowledgeItems
  +Validate()
  +IsValidHttpUrl(string) bool
 }
 class KnowledgeItem {
  +int ProjectId
  +string Title
  +string Category
  +string Content
  +Project Project
  +Validate()
  +IsValidCategory(string) bool
 }
 class IRepository~T~ {
  <<interface>>
  +GetAll() List~T~
  +Find(predicate) List~T~
  +GetById(int) T
  +Add(T) T
  +Update(T)
  +Delete(int) bool
 }
 class Repository~T~
 class AppDbContext
 class DatabaseInitializer
 class IAiService {
  <<interface>>
  +string Endpoint
  +string SelectedModel
  +GetAvailableModelsAsync() Task~List~string~~
  +AskAsync(Project, List~KnowledgeItem~, string) Task~string~
 }
 class OllamaAiService
 class GeminiAiService
 class ProjectFileReader {
  +ReadProjectContext(string, int) string
  +ExtractKnowledgeItems(int, string) List~KnowledgeItem~
  +InspectProjectMetadata(string) Tuple
 }
 class PdfService {
  +ExportProjectToPdf(Project, List~KnowledgeItem~, string)
  +BuildProjectReport(Project, List~KnowledgeItem~) XtraReport
 }
 class MainForm
 class ProjectForm
 class KnowledgeForm

 BaseEntity <|-- Project
 BaseEntity <|-- KnowledgeItem
 Project "1" --> "*" KnowledgeItem
 IRepository <|.. Repository
 Repository --> AppDbContext
 DatabaseInitializer --> AppDbContext
 IAiService <|.. OllamaAiService
 IAiService <|.. GeminiAiService
 OllamaAiService --> ProjectFileReader
 GeminiAiService --> ProjectFileReader
 MainForm --> IRepository
 MainForm --> IAiService
 MainForm --> PdfService
 MainForm --> ProjectFileReader
 MainForm --> ProjectForm : opens modal
 MainForm --> KnowledgeForm : opens modal
```

#### Kullanım Senaryosu Diyagramı (Use-Case — PlantUML)
```plantuml
@startuml
actor "Geliştirici" as Developer
rectangle "Project Brain Lite" {
 usecase "Projeleri Yönet (CRUD)" as P
 usecase "Proje Klasörünü Bağla ve Doküman Tara" as F
 usecase "Proje Bilgilerini Yönet (CRUD)" as K
 usecase "AI Asistanına Soru Sor (Gemini / Ollama)" as A
 usecase "PDF Raporu Dışa Aktar (XtraReports)" as R
}
Developer --> P
Developer --> F
Developer --> K
Developer --> A
Developer --> R
@enduml
```

#### Aktivite Diyagramı (Activity Diagram)
```mermaid
flowchart TD
 A[Uygulama Başlatılır & DatabaseInitializer.Initialize] --> B[MainForm Yüklenir & AI Modelleri Algılanır]
 B --> C{Kullanıcı İşlemi}
 C --> D[Projeler: Ekle / Düzenle / Sil]
 C --> E[Proje Bilgileri: Ekle / Düzenle / Sil / Klasörden Tara]
 C --> F[AI Asistan: Proje ve Model Seç, Soru Sor]
 C --> P[Projeler: PDF Olarak Kaydet]
 D --> G{Girdi Geçerli mi?}
 E --> G
 G -->|Evet| H[Repository ile Kaydet & Arayüzü Yenile]
 G -->|Hayır| I[Türkçe Doğrulama Uyarısı Göster]
 F --> J[Seçili Proje Bilgileri + Yerel Dosyaları Oku]
 J --> K[Asenkron HTTP İsteği: Gemini veya Ollama]
 K --> L[Türkçe Yanıtı veya Net Hata Mesajını Göster]
 P --> M[SaveFileDialog & XtraReport PDF Kaydet]
```

#### Sıra Diyagramı (Sequence Diagram — AI Soru-Cevap Akışı)
```mermaid
sequenceDiagram
 actor User as Geliştirici
 participant UI as MainForm
 participant Repo as Repository~KnowledgeItem~
 participant Reader as ProjectFileReader
 participant AI as IAiService (Gemini / Ollama)
 participant API as Gemini API / Yerel Ollama
 User->>UI: Proje ve model seçer, soruyu gönderir
 UI->>Repo: Find(k => k.ProjectId == selectedProject.Id)
 Repo-->>UI: Yalnızca seçili proje kayıtları
 UI->>AI: AskAsync(project, knowledge, question, ct)
 AI->>Reader: ReadProjectContext(project.LocalPath)
 Reader-->>AI: Güvenli filtrelenmiş doküman ve kod bağlamı
 AI->>API: Asenkron HTTP POST (Türkçe sistem kuralları + veri bloğu)
 API-->>AI: Türkçe yanıt veya HTTP/zaman aşımı hatası
 AI-->>UI: Sonuç (proje değiştiyse eski yanıt atılır)
 UI-->>User: Salt okunur yanıt kartında gösterilir
```

#### İletişim Diyagramı (Interaction / Communication Diagram)
```mermaid
flowchart LR
 U[Geliştirici] -->|1 Seçim / İşlem| F[MainForm]
 F -->|2 CRUD| R[Repository]
 R -->|2.1 Kısa ömürlü DbContext| D[(SQLite - LocalAppData)]
 F -->|3 Doküman Tarama| FR[ProjectFileReader]
 FR -->|3.1 BFS Okuma| FS[(Yerel Proje Klasörü)]
 F -->|4 AskAsync| A[GeminiAiService / OllamaAiService]
 A -->|4.1 HTTPS / HTTP| LLM[Gemini API / Ollama]
 LLM -->|4.2 JSON Yanıt| A
 F -->|5 ExportProjectToPdf| P[PdfService / XtraReports]
 P -->|5.1 PDF Yaz| PDF[(PDF Dosyası)]
 F -->|6 Sonuç Gösterimi| U
```

---

## 3. PROJE GERÇEKLEŞTİRİLMESİ

### 3.1 Ekran Görüntüleri ve Form Açıklamaları

Uygulama arayüzü DevExpress WinForms `26.1.7` (`SkinStyle.WXI`) kullanılarak geliştirilmiştir. Sol gezinme menüsü `XtraTabControl` içindeki üç sekmeyi (`Projeler`, `Proje Bilgileri`, `AI Asistan`) yönetir.

#### 3.1.1 Ana Pencere — Projeler Sekmesi (`MainForm`)
Kayıtlı projeleri `GridControl` üzerinde listeler (`Id`, `Proje Adı`, `Teknolojiler`, `Oluşturulma Tarihi`). Üst araç çubuğunda `Yeni Proje`, `Düzenle`, `Sil` ve sağda `PDF Olarak Kaydet` düğmeleri bulunur. Alt bölümdeki **Proje Detayları** kartı seçili projenin açıklamasını, teknolojilerini, tıklanabilir GitHub bağlantısını ve yerel proje dosya/klasör yolunu gösterir.

![Projeler Sekmesi](screenshots/01-main-projeler.png)

#### 3.1.2 Proje Ekle / Düzenle Penceresi (`ProjectForm`)
Modal `XtraForm` penceresidir. Zorunlu `Proje Adı *`, isteğe bağlı `Açıklama`, `Teknolojiler`, `GitHub URL` ve bilgisayardan klasör (`Klasör`) veya dosya (`Dosya`) seçmeye yarayan `Proje Dosyası` alanlarını içerir. Klasör seçildiğinde boş açıklama ve teknoloji alanları proje dosyalarından otomatik önerilir; kayıt sırasında klasördeki dokümanlar `Proje Bilgileri` sekmesine aktarılır.

![ProjectForm Modal Penceresi](screenshots/02-project-form.png)

#### 3.1.3 Ana Pencere — Proje Bilgileri Sekmesi (`MainForm`)
Üst bölümde `LookUpEdit` proje seçicisi ve `Bilgi Ekle`, `Düzenle`, `Sil`, `Klasörden Tara` düğmeleri yer alır. Tablo yalnızca seçili projeye ait bilgi kayıtlarını listeler. Alt bölümdeki **Bilgi Önizlemesi** kartı seçili bilgi kaydının başlığını, kategorisini ve tam içeriğini okunabilir biçimde sunar.

![Proje Bilgileri Sekmesi](screenshots/03-main-proje-bilgileri.png)

#### 3.1.4 Bilgi Ekle / Düzenle Penceresi (`KnowledgeForm`)
Seçili projeye ait yeni bir bilgi kaydı eklemek veya mevcut kaydı güncellemek için kullanılır. `Başlık *`, sabit seçenekli `Kategori *` (`Kurulum`, `Mimari`, `Veritabanı`, `Diğer`) ve çok satırlı `İçerik *` alanlarını Türkçe doğrulama kurallarıyla denetler.

![KnowledgeForm Modal Penceresi](screenshots/04-knowledge-form.png)

#### 3.1.5 Ana Pencere — AI Asistan Sekmesi (`MainForm`)
Proje seçicisi (`LookUpEdit`), aktif sağlayıcıdan otomatik algılanan model seçicisi (`ComboBoxEdit`) + yenileme düğmesi, güncel soru-cevap alanı ve alt bölümde soru giriş çubuğu + `Soru Sor` düğmesi bulunur. Aşağıdaki gerçek ekran görüntüsünde seçili projenin verilerine dayalı Türkçe yanıt görülmektedir:

![AI Asistan — Proje Verilerine Dayalı Yanıt](screenshots/05-main-ai-asistan.png)

Aşağıdaki ikinci ekran görüntüsünde ise proje verilerinde yer almayan bir soru sorulduğunda modelin uydurma bilgi üretmeden eksikliği açıkça bildirdiği doğrulanmıştır:

![AI Asistan — Eksik Bilgi Bildirimi](screenshots/06-main-ai-unknown.png)

### 3.2 Veritabanı Tasarımı ve ER Diyagramı
Veritabanı `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` yolunda SQLite motoru üzerinde tutulur ve tam olarak iki tablodan oluşur: `Projects` ve `KnowledgeItems`. `Foreign Keys=True` bağlantı parametresi ve EF Core `DeleteBehavior.Cascade` ayarı ile bir proje silindiğinde ilişkili tüm bilgi kayıtları otomatik olarak silinir. `KnowledgeItems.ProjectId` üzerinde performans için indeks tanımlıdır.

```mermaid
erDiagram
 Projects ||--o{ KnowledgeItems : "contains (CASCADE DELETE)"
 Projects {
  int Id PK
  string Name "NOT NULL"
  string Description "NOT NULL"
  string Technologies "NOT NULL"
  string GitHubUrl "NULL"
  string LocalPath "NULL"
  datetime CreatedAt "UTC NOT NULL"
 }
 KnowledgeItems {
  int Id PK
  int ProjectId FK "Indexed NOT NULL"
  string Title "NOT NULL"
  string Category "Kurulum|Mimari|Veritabani|Diger"
  string Content "NOT NULL"
  datetime CreatedAt "UTC NOT NULL"
 }
```

### 3.3 OOP (Nesne Tabanlı Programlama) Eşleştirmesi

| OOP Kavramı | Uygulamadaki Karşılığı |
|---|---|
| **Soyutlama (Abstraction)** | `BaseEntity` soyut sınıfı (`Id`, `CreatedAt`, `abstract Validate()`); `IRepository<T>` ve `IAiService` arayüzleri |
| **Kalıtım (Inheritance)** | `Project : BaseEntity`, `KnowledgeItem : BaseEntity`, `MainForm / ProjectForm / KnowledgeForm : XtraForm` |
| **Kapsülleme (Encapsulation)** | Varlık doğrulama ve normalleştirme kuralları `Project.Validate()` ve `KnowledgeItem.Validate()` içinde; API anahtarı `GeminiAiService` içinde `private readonly` tutulur ve dışarıya sızdırılmaz |
| **Çok Biçimlilik (Polymorphism)** | `MainForm` yalnızca `IAiService` ile konuşur; çalışma zamanında yapılandırmaya göre `GeminiAiService` veya `OllamaAiService` çalışır. `Repository<T>` her `BaseEntity` türevi için `entity.Validate()` metodunu çok biçimli olarak çağırır |
| **Generic Programlama** | `IRepository<T>` ve `Repository<T> where T : BaseEntity` ile tekrar eden CRUD kodunun tek merkezden yönetilmesi |
| **Sorumluluk Ayrımı (SoC)** | `Models`, `Data`, `Services`, `Forms` katmanları ayrıdır; formlar doğrudan SQL yazmaz |

### 3.4 PDF Rapor Çıktısı Örneği
`PdfService`, DevExpress `XtraReport` nesnesi oluşturarak proje başlığını, özet metadata tablosunu (`Açıklama`, `Teknolojiler`, `GitHub URL`, `Yerel Konum`, `Oluşturulma (UTC)`, `Rapor Tarihi (UTC)`), tüm bilgi kayıtlarını ve sayfa numarasını (`Sayfa X / Y`) A4 biçiminde dışa aktarır.

Gerçek üretilmiş ve görsel olarak doğrulanmış örnek PDF çıktısı depoda yer almaktadır: **[samples/sample-project-report.pdf](samples/sample-project-report.pdf)** (`Segoe UI` yazı tipiyle `ğ, Ğ, ü, Ü, ş, Ş, ı, İ, ö, Ö, ç, Ç` karakterlerinin tamamı doğru işlenmiştir).

### 3.5 Doğrulama ve Test Sonuçları
Otomatik test paketi (`tests/ProjectBrainLite.Tests`) **22 Aralık 2026** itibarıyla **28/28 başarılı** (`0` uyarı, `0` hata) olarak çalışmaktadır:
- **Veri Katmanı (`DataLayerTests` — 13 test):** Proje ve bilgi CRUD, `LocalApplicationData` yolu, 2 tablo + `ProjectId` indeksi doğrulaması, boş ad / geçersiz URL / geçersiz kategori / yabancı anahtar reddi, kademeli silme izolasyonu, kısa ömürlü bağlamlar arası kalıcılık, boş veritabanı dayanıklılığı ve `LocalPath` sütunu olmayan eski SQLite veritabanının veri kaybı olmadan yükseltilmesi.
- **Arayüz İş Akışları (`UiWorkflowTests` — 5 STA WinForms testi):** Üç Türkçe sekme, boş durumda düğmelerin devre dışı bırakılması, proje/bilgi filtreleme, modal form doğrulamaları ve bekleyen AI isteği sırasında proje değiştirildiğinde eski yanıtın iptal edilerek ekrana yazılmaması.
- **Yapay Zekâ ve Dosya Tarama (`AiServiceTests` — 7 test):** Türkçe istem kuralları, boş soru doğrulaması, çevrimdışı Ollama hata yönetimi, zaman aşımı yönetimi, yerel Ollama (`qwen2.5:1.5b`) ile gerçek bilinen/bilinmeyen soru testi, `GeminiAiService` yanıt/hata ayrıştırma ve anahtar sızdırmama testi, `ProjectFileReader` BFS dosya/doküman çıkarma ve `.env`/`bin` hariç tutma testi.
- **PDF Dışa Aktarım (`PdfServiceTests` — 3 test):** Türkçe karakterli çoklu kayıt PDF üretimi, boş bilgi listeli proje PDF üretimi ve geçersiz dosya yolu doğrulaması.

Ayrıntılı kabul test matrisi için bkz. [docs/TESTS.md](TESTS.md).

---

## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

### 4.1 Planlanan Ancak Henüz Tamamlanmayan Modüller
- **Faz 6 — Windows Kurulum Paketi (`setup.exe`):** `installer/README.md` dosyasında planlanan Inno Setup kurulum paketi, geliştirme bilgisayarında Inno Setup (`iscc.exe`) kurulu olmadığı için henüz derlenmemiştir (`T12` kabul testi bu nedenle `NOT RUN` olarak işaretlenmiştir). Uygulama şu an `dotnet build` / `dotnet run` veya derlenmiş `.exe` üzerinden doğrudan çalıştırılabilmektedir.

### 4.2 Gelecek Sürümler İçin Önerilen Özellikler
- Inno Setup kurulum betiğinin (`.iss`) tamamlanıp `Setup.exe` yayınlanması,
- Kullanıcı arayüzünden Ollama / Gemini sağlayıcı geçişi ve yerel ayar ekranı,
- Bilgi kayıtları içinde metin/kategori bazlı hızlı arama ve filtreleme,
- Dışa aktarılan PDF raporlarına opsiyonel proje dosya ağacı özeti eklenmesi.

---

## 5. PROJE TESLİM VE KURULUM

### Kaynak Koddan Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   ```powershell
   git clone https://github.com/alaamadii/YMH219-finalProject.git
   cd YMH219-finalProject
   ```
2. Çözümü derleyin ve testleri çalıştırın:
   ```powershell
   dotnet build ProjectBrainLite.sln --configuration Debug
   dotnet test ProjectBrainLite.sln --configuration Debug --no-build
   ```
3. Uygulamayı başlatın:
   ```powershell
   dotnet run --project src/ProjectBrainLite/ProjectBrainLite.csproj
   ```
4. **Veri ve Yapılandırma Konumu:**
   - SQLite veritabanı ilk açılışta `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` konumunda otomatik oluşturulur.
   - Çevrimdışı yerel AI için Ollama servisinin (`http://localhost:11434`) çalışır durumda olması yeterlidir.
   - İsteğe bağlı Gemini API kullanımı için `%LOCALAPPDATA%\ProjectBrainLite\.env` dosyasına `GEMINI_API_KEY=<anahtar>` satırı eklenebilir (Git'e dahil edilmez).
5. **Gelecek Kurulum Paketi (Faz 6):** Release derlemesi sonrası Inno Setup ile `Setup.exe` üretimi planı [installer/README.md](../installer/README.md) dosyasında belgelenmiştir.

---

## 6. SONUÇ

### Avantajlar
- Tamamen yerel SQLite depolama sayesinde CRUD ve PDF raporlama işlemleri internet bağlantısı olmadan çalışır.
- Hem çevrimdışı yerel Ollama hem de hızlı bulut Gemini desteği tek bir `IAiService` arayüzü arkasında temiz biçimde sunulmuştur.
- Yerel proje klasöründen doküman tarama (`Klasörden Tara`) özelliği geliştirici oryantasyon sürecini ciddi ölçüde hızlandırır.
- DevExpress WXI arayüzü ve XtraReports çıktıları kurumsal düzeyde okunabilirlik ve tam Türkçe karakter uyumu sağlar.

### Kısıtlar
- Yerel küçük LLM modelleri (`1.5B–3B`) CPU üzerinde daha yavaş yanıt verebilmekte ve karmaşık çoklu doküman özetlerinde Gemini gibi büyük modellere göre daha kısa yanıt üretebilmektedir.
- DevExpress tasarım/derleme bağımlılığı nedeniyle projeyi kaynak koddan derlemek için geçerli bir DevExpress kurulumu ve yerel NuGet kaynağı gereklidir.

### Karşılaşılan Zorluklar ve Çözümler
1. **Bölgesel Takvim Biçimi (Hicri Tarih Görünümü):** Windows sistem yerel ayarları nedeniyle `GridControl` tarih sütunu ilk aşamada Hicri tarih (`1448-...`) göstermiş; `CultureInfo.InvariantCulture` ve `dd.MM.yyyy` biçimlendirmesi eklenerek Miladi takvim standardı sağlanmıştır.
2. **Büyük Proje Klasörlerinde Dosya Limitine Takılma:** Derinlik öncelikli (DFS) tarama, `ArtProduction/` gibi çok sayıda ikili görsel/3B dosya içeren alt klasörlerde limit dolduğu için `docs/` klasörüne ulaşamamıştır. Genişlik öncelikli tarama (BFS), Unity/derleme önbellek klasörlerinin (`Library`, `Temp`, `bin`, `obj`) hariç tutulması ve yalnızca okunabilir doküman/kaynak dosyalarının önceliklendirilmesiyle sorun çözülmüştür.
3. **Mevcut SQLite Veritabanı Şema Güncellemesi:** `LocalPath` alanı eklendiğinde EF Core `EnsureCreated()` mevcut kullanıcı veritabanını değiştirmediği için `DatabaseInitializer` içine `PRAGMA table_info('Projects')` kontrolü ve güvenli `ALTER TABLE` geçişi eklenerek veri kaybı önlenmiştir.
4. **WinForms Çok Satırlı Metin Biçimlendirme:** LLM yanıtlarındaki Unix `\n` satır sonları WinForms `MemoEdit` içinde tek satırda birleştiği için `Environment.NewLine` normalizasyonu uygulanmıştır.
5. **Eski Asenkron AI Yanıtları:** İstek sürerken proje değiştirildiğinde eski yanıtın yeni seçilen projede görünmesini engellemek için `CancellationTokenSource` ve artan istek sürüm sayacı (`_aiRequestVersion`) kullanılmıştır.

---

## 7. KAYNAKLAR VE YAPAY ZEKÂ DESTEĞİ BEYANI

### Kaynaklar
1. Proje GitHub Deposu: https://github.com/alaamadii/YMH219-finalProject
2. Microsoft .NET & Windows Forms Dokümantasyonu: https://learn.microsoft.com/dotnet/desktop/winforms/
3. Microsoft Entity Framework Core & SQLite Dokümantasyonu: https://learn.microsoft.com/ef/core/providers/sqlite/
4. DevExpress WinForms ve XtraReports Dokümantasyonu: https://docs.devexpress.com/WindowsForms/
5. Ollama REST API Dokümantasyonu: https://github.com/ollama/ollama/blob/main/docs/api.md
6. Google Gemini API Dokümantasyonu: https://ai.google.dev/gemini-api/docs
7. xUnit.net Test Çatısı Dokümantasyonu: https://xunit.net/

### Yapay Zekâ Desteği Beyanı
Bu projenin mimari planlama, C#/.NET kod geliştirme, DevExpress arayüz iyileştirme, birim/entegrasyon test yazımı ve teknik dokümantasyon hazırlama aşamalarında üretken yapay zekâ kodlama asistanından destek alınmıştır. Üretilen tüm kodlar, testler, ekran görüntüleri, PDF çıktısı ve rapor içerikleri proje geliştiricisi (ALAA K M MADI) tarafından yerel Windows ortamında gerçek derleme, çalıştırma ve testlerle doğrulanmış, incelenmiş ve akademik dürüstlük ilkeleri gereği açıkça beyan edilmiştir.
