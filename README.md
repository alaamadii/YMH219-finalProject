# Project Brain Lite

**Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi**

> **Ders:** YMH219 – Nesne Tabanlı Programlama  
> **Geliştirici:** ALAA K M MADI  
> **Fakülte / Bölüm:** Fırat Üniversitesi, Teknoloji Fakültesi, Yazılım Mühendisliği  
> **GitHub Deposu:** https://github.com/alaamadii/YMH219-finalProject

---

## Rapor Föyü / Proje Final Raporu

> **Bu dosya projenin resmi final raporu (PDF rapor föyü) dosyasıdır:** **[docs/ProjectBrainLite-Rapor.pdf](docs/ProjectBrainLite-Rapor.pdf)**  
> *(Markdown sürümü: [docs/REPORT.md](docs/REPORT.md))*

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219** resmi rapor şablonu temel alınarak hazırlanan 15 sayfalık tam akademik final raporu (kapak, önsöz, özet, içindekiler, GANT ve tüm 5 UML diyagramı, gerçek uygulama ekran görüntüleri, ER diyagramı, OOP eşleştirmesi, DevExpress XtraReports PDF çıktısı, 28/28 test sonuçları, eksiklik analizi, teslim/kurulum adımları, sonuç ve yapay zekâ beyanı) doğrudan **[docs/ProjectBrainLite-Rapor.pdf](docs/ProjectBrainLite-Rapor.pdf)** dosyasında yer almaktadır.

---

## Proje Özeti

**Project Brain Lite**, yazılım projelerine ait teknik bilgilerin, kurulum notlarının, mimari açıklamaların ve yerel proje dokümanlarının tek bir Windows masaüstü uygulamasında düzenli şekilde saklanmasını, yapay zekâ destekli Türkçe soru-cevap yapılmasını ve profesyonel PDF raporu olarak dışa aktarılmasını sağlayan bir geliştirici oryantasyon uygulamasıdır.

### Temel Özellikler

1. **Proje Yönetimi (`Projeler` Sekmesi)**
   - DevExpress `GridControl` ile proje listeleme ve alt bölümde **Proje Detayları** kartı (tıklanabilir GitHub bağlantısı ve yerel klasör/dosya yolu).
   - Modal `ProjectForm` üzerinden proje ekleme, düzenleme, doğrulama (zorunlu proje adı, isteğe bağlı geçerli HTTP/HTTPS GitHub URL) ve yerel klasör/dosya seçimi (**Klasör** / **Dosya**).
   - Klasör seçildiğinde boş `Açıklama` ve `Teknolojiler` alanlarını proje dosyalarından otomatik algılama ve mevcut dokümanları **Proje Bilgileri** sekmesine otomatik aktarma.
   - Kademeli silme (CASCADE DELETE) uyarılı silme onayı.
2. **Proje Bilgi Tabanı (`Proje Bilgileri` Sekmesi)**
   - `LookUpEdit` proje seçicisi ile yalnızca seçili projeye ait bilgi kayıtlarını görüntüleme.
   - Modal `KnowledgeForm` ile `Kurulum`, `Mimari`, `Veritabanı`, `Diğer` kategorilerinde bilgi ekleme, düzenleme ve silme.
   - **`Klasörden Tara`** düğmesi ile seçili projenin bilgisayar üzerindeki klasöründeki dokümanları (`README.md`, `docs/*.md` vb.) yineleme oluşturmadan otomatik olarak bilgi tabanına aktarma/güncelleme.
   - Alt bölümde seçili kaydın tam içeriğini okunabilir şekilde gösteren **Bilgi Önizlemesi** kartı.
3. **Yapay Zekâ Asistanı (`AI Asistan` Sekmesi)**
   - `IAiService` soyutlaması altında iki gerçek sağlayıcı:
     - **Google Gemini REST API (`GeminiAiService`)**: Yerel ve Git dışı bir `GEMINI_API_KEY` yapılandırıldığında otomatik etkinleşir (varsayılan: `gemini-3.5-flash-lite`, geniş 110.000 karakter yerel dosya bağlamı).
     - **Yerel Ollama (`OllamaAiService`)**: API anahtarı tanımlı değilse otomatik olarak `http://localhost:11434` üzerinden yüklü yerel modelleri algılayıp kullanır (varsayılan çevrimdışı yerel çalışma).
   - Yalnızca seçili projenin metadata bilgilerini, o projeye ait `KnowledgeItems` kayıtlarını ve varsa yerel proje klasöründeki doküman/kaynak kodları (`ProjectFileReader` — BFS tarama, `.git`/`bin`/`obj`/`Library`/`node_modules` ve hassas `.env`/anahtar dosyalarını otomatik hariç tutma) gönderir.
   - Asenkron HTTP çağrıları, yükleme göstergesi (`MarqueeProgressBarControl`), zaman aşımı ve çevrimdışı hata yönetimi, proje değiştirildiğinde bekleyen isteğin iptal edilmesi ve eski yanıtların temizlenmesi.
   - Yalnızca verilen proje verilerine dayanan düz metin Türkçe yanıtlar; bilgi eksikse tahmin yürütmeden açıkça belirtme.
4. **PDF Rapor Dışa Aktarımı (`PdfService`)**
   - **DevExpress XtraReports** (`XtraReport`, `XRTable`, `XRLabel`, `XRLine`, `XRPageInfo`) ile tam Türkçe karakter destekli (`Segoe UI`) A4 proje raporu oluşturma.
   - `SaveFileDialog` üzerinden kaydetme ve dosya/izin hatalarını Türkçe mesajlarla yönetme.
5. **Yerel SQLite Kalıcılığı (EF Core 10)**
   - `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` konumunda iki tablo (`Projects` ve `KnowledgeItems`), zorunlu yabancı anahtar, `ProjectId` indeksi, kademeli silme, UTC zaman damgaları ve her işlem için kısa ömürlü `AppDbContext`.
   - Mevcut eski veritabanlarını veri kaybı olmadan güncelleyen otomatik şema kontrolü (`LocalPath` sütunu).

---

## Teknoloji Yığını

| Katman | Teknoloji / Sürüm |
|---|---|
| Dil ve Platform | C#, `.NET 10` (`net10.0-windows`), WinForms |
| Arayüz (UI) | DevExpress WinForms `26.1.7` (`DevExpress.Win.Design`, `SkinStyle.WXI`) |
| Veritabanı ve ORM | Entity Framework Core `10.0.16` (`Microsoft.EntityFrameworkCore.Sqlite`), SQLite |
| Yapay Zekâ | `HttpClient` — Google Gemini REST API (`GeminiAiService`) & Yerel Ollama `0.40.24` (`OllamaAiService`) |
| PDF Raporlama | DevExpress XtraReports (`26.1.7`) |
| Test | xUnit `2.9.3`, `Microsoft.NET.Test.Sdk` `17.14.1` (**28/28** test başarılı) |
| Kurulum Paketi (Planlı) | Inno Setup (Faz 6 kapsamında planlanmıştır) |

---

## Proje Dizin Yapısı

```text
ProjectBrainLite.sln
├── README.md                              # Proje genel bakış ve çalıştırma kılavuzu
├── AGENTS.md                              # Uygulama ve teslim kuralları
├── src/ProjectBrainLite/
│   ├── ProjectBrainLite.csproj            # .NET 10 WinForms + DevExpress + EF Core SQLite
│   ├── Program.cs                         # Giriş noktası, WXI tema ve DB başlatma
│   ├── Models/
│   │   ├── BaseEntity.cs                  # Ortak Id, CreatedAt (UTC) ve Validate()
│   │   ├── Project.cs                     # Proje varlığı ve doğrulama kuralları
│   │   └── KnowledgeItem.cs               # Bilgi kaydı varlığı ve kategori kuralları
│   ├── Data/
│   │   ├── AppDbContext.cs                # EF Core SQLite bağlamı (2 tablo, FK, cascade)
│   │   ├── DatabaseInitializer.cs         # LocalApplicationData DB oluşturma ve şema kontrolü
│   │   ├── IRepository.cs                 # Generic CRUD arayüzü
│   │   └── Repository.cs                  # Kısa ömürlü DbContext kullanan generic repository
│   ├── Services/
│   │   ├── IAiService.cs                  # Yapay zekâ servis arayüzü
│   │   ├── OllamaAiService.cs             # Yerel Ollama istemcisi ve istem (prompt) oluşturucu
│   │   ├── GeminiAiService.cs             # Google Gemini API istemcisi ve güvenli anahtar yükleyici
│   │   ├── ProjectFileReader.cs           # Güvenli BFS klasör/dosya tarayıcı ve doküman çıkarıcı
│   │   └── PdfService.cs                  # DevExpress XtraReports Türkçe PDF üreticisi
│   └── Forms/
│       ├── UiTheme.cs                     # WXI uyumlu renk paleti, bileşen stilleri ve vektör ikonlar
│       ├── MainForm.cs                    # 3 sekmeli ana pencere (Projeler, Proje Bilgileri, AI Asistan)
│       ├── ProjectForm.cs                 # Proje ekleme/düzenleme ve klasör/dosya seçme penceresi
│       └── KnowledgeForm.cs               # Bilgi ekleme/düzenleme penceresi
├── tests/ProjectBrainLite.Tests/
│   ├── DataLayerTests.cs                  # CRUD, ilişki, kademeli silme, doğrulama, şema yükseltme testleri
│   ├── UiWorkflowTests.cs                 # STA WinForms arayüz, boş durum ve eski yanıt engelleme testleri
│   ├── AiServiceTests.cs                  # Ollama canlı testi, Gemini, çevrimdışı/zaman aşımı ve dosya tarama testleri
│   └── PdfServiceTests.cs                 # Türkçe karakterli PDF dışa aktarım testleri
├── docs/
│   ├── REPORT.md                          # RESMİ FİNAL RAPORU (RAPOR FÖYÜ)
│   ├── SPEC.md                            # Teknik şartname
│   ├── PLAN.md                            # Uygulama planı ve tamamlanma durumu
│   ├── DIAGRAMS.md                        # ER, Class, Activity, Use-Case, Sequence, Interaction, Gantt
│   ├── TESTS.md                           # Kabul test matrisi ve gerçek sonuçlar
│   ├── ENVIRONMENT.md                     # Doğrulanmış yerel Windows ortam bilgileri
│   ├── screenshots/                       # Gerçek uygulama ekran görüntüleri (6 adet)
│   └── samples/sample-project-report.pdf  # Gerçek DevExpress XtraReports örnek PDF çıktısı
└── installer/
    └── README.md                          # Faz 6 Inno Setup kurulum paketi planı
```

---

## Kurulum, Derleme ve Çalıştırma

### Ön Koşullar
- Windows 10/11 (x64)
- Visual Studio 2026 (.NET Masaüstü Geliştirme) ve `.NET 10` masaüstü çalışma zamanı / uyumlu SDK
- Geçerli lisanslı DevExpress WinForms / XtraReports (`26.1.7` yerel NuGet kaynağı)
- Yapay zekâ için:
  - **Yerel çalışma (varsayılan):** [Ollama](https://ollama.com/) (`http://localhost:11434`) ve yüklü bir model (ör. `qwen2.5:1.5b` veya `qwen2.5-coder:3b`)
  - **İsteğe bağlı Gemini API:** `%LOCALAPPDATA%\ProjectBrainLite\.env` dosyasında veya ortam değişkeninde `GEMINI_API_KEY=...` (API anahtarları **asla** Git deposuna eklenmez).

### Komutlar

```powershell
# 1. Çözümü derleyin
dotnet build ProjectBrainLite.sln --configuration Debug

# 2. Tüm otomatik testleri çalıştırın (28 test)
dotnet test ProjectBrainLite.sln --configuration Debug --no-build --verbosity normal

# 3. Masaüstü uygulamasını başlatın
dotnet run --project src/ProjectBrainLite/ProjectBrainLite.csproj
```

Veritabanı ilk çalıştırmada otomatik olarak `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` konumunda oluşturulur.

---

## Ekran Görüntüleri ve Örnek PDF

| Ekran | Görsel / Dosya |
|---|---|
| Ana Pencere — Projeler ve Proje Detayları | [docs/screenshots/01-main-projeler.png](docs/screenshots/01-main-projeler.png) |
| Proje Ekle / Düzenle Penceresi (`ProjectForm`) | [docs/screenshots/02-project-form.png](docs/screenshots/02-project-form.png) |
| Ana Pencere — Proje Bilgileri ve Önizleme | [docs/screenshots/03-main-proje-bilgileri.png](docs/screenshots/03-main-proje-bilgileri.png) |
| Bilgi Ekle / Düzenle Penceresi (`KnowledgeForm`) | [docs/screenshots/04-knowledge-form.png](docs/screenshots/04-knowledge-form.png) |
| AI Asistan — Proje Verilerine Dayalı Türkçe Yanıt | [docs/screenshots/05-main-ai-asistan.png](docs/screenshots/05-main-ai-asistan.png) |
| AI Asistan — Eksik Bilgi Bildirimi | [docs/screenshots/06-main-ai-unknown.png](docs/screenshots/06-main-ai-unknown.png) |
| DevExpress XtraReports Örnek PDF Çıktısı | [docs/samples/sample-project-report.pdf](docs/samples/sample-project-report.pdf) |

---

## Tüm Dokümantasyon Dosyaları

- **[Proje Final Raporu — Resmi PDF Rapor Föyü](docs/ProjectBrainLite-Rapor.pdf)** *(Teslim PDF raporu)*
- [Proje Final Raporu (Markdown)](docs/REPORT.md)
- [Teknik Şartname](docs/SPEC.md)
- [Uygulama Planı ve Faz Durumu](docs/PLAN.md)
- [Sistem Diyagramları (ER ve UML)](docs/DIAGRAMS.md)
- [Kabul Test Matrisi ve Sonuçlar](docs/TESTS.md)
- [Doğrulanmış Geliştirme Ortamı](docs/ENVIRONMENT.md)
- [Kurulum Paketi Planı (Faz 6)](installer/README.md)
- [Geliştirme Kuralları](AGENTS.md)

---

## Durum ve Yapay Zekâ Desteği Beyanı

- **Tamamlanan Fazlar:** Faz 0 (Ortam), Faz 1 (Veri Katmanı ve CRUD), Faz 2 (DevExpress Türkçe Arayüz), Faz 3 (AI Entegrasyonu ve PDF Dışa Aktarımı), Faz 4 (Otomatik ve Canlı Doğrulama — **28/28** test başarılı), Faz 5 (Final Raporu / Rapor Föyü ve Güncel Ekran Görüntüleri).
- **Planlanan / Bekleyen:** Faz 6 (Inno Setup `setup.exe` kurulum paketi; yerel bilgisayarda Inno Setup kurulu olmadığı için kurulum yürütülebilir dosyası henüz üretilmemiştir).
- **Yapay Zekâ Desteği Beyanı:** Bu projenin geliştirme, test ve dokümantasyon süreçlerinde üretken yapay zekâ asistanından yararlanılmıştır. Tüm kaynak kodlar, mimari kararlar, testler ve dokümanlar öğrenci tarafından incelenmiş, çalıştırılarak doğrulanmış ve sorumluluğu üstlenilmiştir. Ayrıntılı beyan [docs/REPORT.md](docs/REPORT.md) Bölüm 7'de yer almaktadır.
