# YMH 219 - Not Defteri Uygulaması (Dosya İşlemleri + JSON Serileştirme)

**Ders:** YMH 219 - Nesne Tabanlı Programlama (C# .NET 8.0 WinForms)  
**Öğrenci:** Abdullah Gümüş (`agumusfu`)  
**Öğrenci Numarası:** 250542016

---

## Proje Hakkında

Bu proje, notları bilgisayarda kalıcı olarak saklayan bir Windows Forms masaüstü not defteri uygulamasıdır. `System.Text.Json` ile nesne serileştirme (serialization) ve `System.IO` (`File`, `StreamWriter`) ile dosya işlemleri kullanılarak uygulama kapatılıp açılsa bile tüm notların güvenle korunması sağlanır.

---

## Ekran Görüntüleri

### Ana Not Düzenleyici ve Biçimlendirme Arayüzü
![Ana Editör Arayüzü](docs/screenshots/main_editor.png)

### Arama ve Kategori Filtreleme
![Arama ve Filtreleme](docs/screenshots/search_filter.png)

---

## Kullanılan Teknolojiler ve Paketler

- **Platform:** C# / .NET 8.0 (`net8.0-windows`) Windows Forms
- **Serileştirme:** `System.Text.Json` (`JsonSerializer`)
- **Dosya İşlemleri:** `System.IO` (`File`, `StreamWriter`)
- **Harici NuGet Paketi:** Bulunmamaktadır (standart .NET 8 SDK ile sıfır bağımlılıkla derlenir)

---

## Proje Yapısı

```text
YMH219-NotepadApp/
├── .gitignore
├── README.md
├── docs/
│   └── screenshots/
│       ├── main_editor.png
│       └── search_filter.png
└── NotepadApp/
    ├── NotepadApp.csproj
    ├── app.ico
    ├── Program.cs
    ├── MainForm.cs
    ├── MainForm.Designer.cs
    ├── Models/
    │   └── NoteItem.cs               # Başlık, içerik, RTF, kategori, oluşturma/düzenleme tarihi
    └── Services/
        └── NoteStorageService.cs     # JSON kaydetme/yükleme, bozuk dosya yedekleme, .txt dışa aktarım
```

---

## Uygulamanın Temel Özellikleri

- **Not Yönetimi (CRUD):** Başlık, kategori ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme.
- **JSON Serileştirme & Otomatik Yükleme:** Tüm notlar `List<NoteItem>` koleksiyonu olarak `%LocalAppData%\YMH219-NotepadApp\notes.json` dosyasına otomatik kaydedilir ve uygulama açıldığında geri yüklenir.
- **Tarih Takibi:** Her notun `Oluşturma` (`CreatedAt`) ve son `Düzenleme` (`UpdatedAt`) tarih-saat bilgisi tutulur ve arayüzde gösterilir.
- **Düz Metin (`.txt`) Dışa Aktarım:** Seçili not `StreamWriter` ile başlık, kategori ve tarih bilgileriyle birlikte `.txt` dosyasına aktarılabilir.
- **Arama ve Kategori Filtreleme:** Başlık/içerik metnine ve kategoriye (`Genel`, `Ders`, `Ödev`, `Kişisel`, `İş`) göre anlık filtreleme.
- **Zengin Metin Biçimlendirme:** `RichTextBox` üzerinde Kalın (`Ctrl+B`), İtalik (`Ctrl+I`), Altı Çizili (`Ctrl+U`) ve yazı boyutu biçimlendirme.
- **Hata Yönetimi:** Kayıt dosyası yoksa temiz başlangıç yapar; bozuk JSON dosyası tespit edildiğinde kullanıcıyı uyarır ve veri kaybını önlemek için bozuk dosyayı `.bak` uzantısıyla yedekler.

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10/11
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Derleme ve Çalıştırma

```powershell
dotnet build NotepadApp/NotepadApp.csproj
dotnet run --project NotepadApp/NotepadApp.csproj
```

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- Notlar yerel kullanıcı dizininde (`%LocalAppData%\YMH219-NotepadApp\notes.json`) saklanır; bulut senkronizasyonu içermez.
- Yazım sırasında yapılan biçimlendirmeler RTF (`RtfContent`) olarak saklanırken, `.txt` dışa aktarımı ve arama işlemleri düz metin (`Content`) alanı üzerinden yürütülür.
