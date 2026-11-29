# 👤 YMH219 - FaceRecognition

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında **C#** ve **.NET 10 Windows Forms** kullanılarak geliştirilen, **OpenCV** tabanlı masaüstü yüz tespiti ve temel benzerlik karşılaştırma uygulamasıdır.

## 📸 Ekran Görüntüleri

> *Not: Uygulama canlı kamera üzerinden yüz doğrulamayı desteklemektedir; ancak macOS üzerinde UTM sanal makinesi kullanıldığı ve Mac kamerası sanal makineye aktarılamadığı için testler ve ekran görüntüleri fotoğraf (görüntü dosyası) üzerinden alınmıştır.*

### Resim Ekleme
![resim ekleme](images/addphoto.png)

### İki Fotoğraf Karşılaştırma ve Benzerlik Yüzdesi
![Karşılaştırma Ekran Görüntüsü](images/ccompare.png)

Uygulama, seçilen bir resim dosyasında veya kameradan alınan canlı görüntüde yüzleri tespit eder. İsteğe bağlı olarak kullanıcının seçtiği yerel ve izinli örnek klasörlerinden iki veya daha fazla etiketi eğitir ve en yakın LBP histogram eşleşmesini yaklaşık benzerlik yüzdesiyle gösterir. Tüm görüntüler tamamen yerel olarak işlenir ve ağ üzerinden hiçbir yere gönderilmez.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

* **Programlama Dili:** C#
* **Platform & Framework:** .NET 10 (`net10.0-windows`) / Windows Forms (WinForms)
* **Algoritmalar:** Yüz tespiti için **Haar Cascade**; etiketleme demosu için **8 komşulu LBP histogramı** ve **ki-kare (Chi-Square) uzaklığı**
* **NuGet Paketleri:**
  * `OpenCvSharp4` (`4.10.0.20240616`)
  * `OpenCvSharp4.runtime.win` (`4.10.0.20240616`)
  * `Magick.NET-Q8-AnyCPU` (`15.1.1`) — AVIF dâhil geniş görüntü formatı desteği için
* **Geliştirme Ortamı (IDE):** Visual Studio 2026
* **Sürüm Kontrolü:** Git & GitHub

---

## 🚀 Kurulum ve Çalıştırma Adımları

### 1. Kurulum
1. **Gereksinimler:** Bilgisayarınızda Windows işletim sistemi, **.NET 10 SDK** ve **Visual Studio 2026** (.NET masaüstü geliştirme bileşenleriyle) kurulu olmalıdır.
2. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/azekra/YMH219-FaceRecognition.git](https://github.com/azekra/YMH219-FaceRecognition.git)
   ```
3. **Projeyi Açın ve Paketleri Yükleyin:**
   `YMH219-FaceRecognition.slnx` dosyasını **Visual Studio 2026** ile açın ve NuGet paketlerinin geri yüklenmesini (Restore) bekleyin.
4. **Çalıştırın:**
   Üst menüden **Başlat (Start)** butonuna tıklayın veya `F5` tuşuna basın. *Haar Cascade* yüz algılama modeli uygulamayla birlikte gelir ve otomatik yüklenir; harici XML dosyası seçmeniz gerekmez.

### 2. Uygulama Kullanımı
* **İki Fotoğraf Karşılaştırma:** `Add image 1` ile ilk fotoğrafı seçin, adını yazıp `Save face` düğmesine basın. Ardından `Add image 2` ile karşılaştırma fotoğrafını seçip `Compare` düğmesine tıklayın; uygulama sonucu ve yaklaşık benzerlik yüzdesini gösterecektir.
* **Canlı Kamera (İsteğe Bağlı):** `Start camera` ve `Stop camera` düğmeleri ile kamerayı yönetebilirsiniz. Kamera açılamazsa başka bir uygulamanın kamerayı kullanmadığını ve Windows kamera izinlerini kontrol edin (UTM gibi sanal makinelerde kamera misafire aktarılmış olmalıdır).
* **Klasör Tabanlı Etiket Eğitimi (İsteğe Bağlı):** `Choose samples` ve `Train labels` düğmelerini kullanın. Eğitim örnekleri bellekte tutulur ve her uygulama açılışında yeniden yapılır.

### 📂 Yerel Örnek Klasörü Yapısı
Her alt klasör bir etiketi temsil eder. En az iki etikette yüz bulunan görüntüler (AVIF, BMP, JPEG, PNG veya TIFF) gereklidir. Birden fazla yüz içeren görüntülerde yalnızca en büyük yüz bölgesi kullanılır:

```text
dataset/
├── VolunteerA/
│   ├── sample-01.jpg
│   └── sample-02.jpg
└── VolunteerB/
    ├── sample-01.jpg
    └── sample-02.jpg
```

---

## ✨ Uygulamanın Temel Özellikleri

* **Resimden Yüz Tespiti:** Seçilen görüntü dosyasında yüzleri algılama ve dikdörtgen ile işaretleme.
* **Fotoğraf Karşılaştırma:** İki fotoğrafı karşılaştırarak saklanan adla eşleşme sonucunu ve yaklaşık benzerlik yüzdesini hesaplama.
* **Canlı Kamera Desteği:** Kamera başlatma/durdurma ve gerçek zamanlı çoklu yüz tespiti.
* **Yerel Etiket Eğitimi:** Kullanıcının yerel klasörleriyle temel LBP histogram benzerlik eşleştirmesi, tahmin etiketi ve yaklaşık benzerlik yüzdesi gösterimi.
* **Hata Yönetimi:** Eksik model, okunamayan görüntü ve kamera erişim hatalarını uygulama içinde anlaşılır şekilde bildirme.
* **Tam Yerel İşleme:** Çevrimiçi servis veya harici kimlik kaynağı kullanmadan tüm görüntüleri cihaz üzerinde işleme.

---

## 📝 Bilinen Sınırlamalar, Geliştirme ve Gizlilik Notları

* **Benzerlik Skoru:** LBP eşleşme yüzdesi sezgisel bir benzerlik değeridir; istatistiksel güven skoru veya kimlik doğrulama yerine geçmez. `Unknown` eşiği de yalnızca gösterim amaçlıdır.
* **Çevresel Etkenler:** Sonuçlar ışık, yüz açısı, görüntü kalitesi ve örnek çeşitliliğinden etkilenir. Bu çalışma güvenlik, gözetim veya gerçek kişileri uzaktan tanıma amacıyla kullanılmamalıdır.
* **Bellek ve Donanım:** Eğitim her başlatmada tekrarlanır, kalıcı model dosyası oluşturulmaz ve örnek görüntülerden yalnızca en büyük tespit edilen yüz kullanılır. Canlı kamera için varsayılan kamera indeksi `0` kullanılır.
* **Gizlilik ve Güvenli Kullanım:** Yalnızca ders kapsamında, yerel ortamda ve açık rıza alınmış gönüllü örnekleri kullanılmalıdır. Kamuya açık alanlarda izinsiz takip veya gizli görüntü toplama amacıyla kullanılmamalıdır. Yüz görüntüleri ve örnek klasörü kesinlikle GitHub deposuna eklenmemelidir.

---

## 👨‍💻 Geliştirici Bilgileri

* **Ad Soyad:** [Enes Zukra]
* **Öğrenci Numarası:** [250541616]
