## ChartSample Windows Forms Uygulaması

Bu proje, `Reveneu` verilerini kullanıcıdan alıp bir `Chart` kontrolü üzerinde çizmek için hazırlanmış basit bir **Windows Forms (.NET Framework)** örneğidir.

### Dosyalar

- **ChartSample.csproj**: Proje dosyası (.NET Framework 4.8, Windows Forms etkin).
- **Program.cs**: Uygulamanın giriş noktası, `MainForm` ile başlatır.
- **MainForm.cs**: Ana form; içinde `chart` kontrolü ve `btnAddData` butonu bulunur.
- **AddRevenueForm.cs**: Veri giriş formu; `txtLocation`, `txtV1`, `txtV2`, `txtV3`, `btnOK`, `btnCancel` içerir.
- **Reveneu.cs**: Model sınıfı; `Location`, `V1`, `V2`, `V3` özelliklerini barındırır.

### Çalıştırma

1. Bu klasörü Visual Studio ile aç.
2. `ChartSample.csproj` projesini başlatılabilir proje olarak ayarla (gerekirse).
3. F5 ile çalıştır.
4. Ana form üzerinde **"Veri Ekle"** butonuna basarak yeni veri setleri ekle; her veri seti için grafikte yeni bir seri çizilir.

