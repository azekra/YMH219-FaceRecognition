# YMH219-FaceRecognition

## Proje ve amaç

Bu Windows masaüstü uygulaması, OpenCV kullanarak seçilen bir resimde veya kameradan alınan görüntüde yüzleri tespit eder. İsteğe bağlı olarak, kullanıcının seçtiği yerel ve izinli örneklerden iki veya daha fazla etiketi eğitir ve en yakın LBP histogram eşleşmesini yaklaşık benzerlik yüzdesiyle gösterir. Görüntüler ağ üzerinden gönderilmez.

## Kullanılan teknolojiler

- C# ve .NET 10 (`net10.0-windows`)
- Windows Forms
- OpenCvSharp4 4.10.0.20240616
- OpenCvSharp4.runtime.win 4.10.0.20240616
- Magick.NET-Q8-AnyCPU 15.1.1 (image decoding, including AVIF)
- Yüz tespiti için Haar Cascade; etiketleme demosu için 8 komşulu LBP histogramı ve ki-kare uzaklığı

## Kurulum ve çalıştırma

1. Windows'ta .NET 10 SDK'yı ve Visual Studio 2026'nın .NET masaüstü geliştirme bileşenlerini kurun.
2. `YMH219-FaceRecognition.slnx` dosyasını Visual Studio'da açıp NuGet paketlerinin geri yüklenmesini bekleyin.
3. Projeyi çalıştırın. Haar Cascade yüz algılama modeli uygulamayla birlikte gelir ve otomatik yüklenir; XML dosyası seçmeniz gerekmez.
4. **Add image 1** ile ilk fotoğrafı seçin, adını yazın ve **Save face** düğmesine basın.
5. **Add image 2** ile karşılaştırma fotoğrafını seçin ve **Compare** düğmesine basın. Uygulama sonucu ve yaklaşık benzerlik yüzdesini gösterir.
6. İsteğe bağlı kamera kullanımı için **Start camera** ve **Stop camera** düğmeleri bulunur. Kamera UTM gibi sanal makinelerde misafire aktarılmış olmalıdır.
7. İsteğe bağlı klasör tabanlı etiket eğitimi için **Choose samples** ve **Train labels** düğmelerini kullanın. Eğitim her uygulama açılışında yeniden yapılır.

Kamera açılamazsa başka bir uygulamanın kamerayı kullanmadığını ve Windows kamera izinlerini kontrol edin.

## Yerel örnek klasörü

Her alt klasör bir etikettir. En az iki etikette yüz bulunan görüntüler gerekir. Görüntü dosyaları AVIF, BMP, JPEG, PNG veya TIFF olabilir. Her görüntüde bir yüz olması önerilir; birden fazla yüz varsa eğitimde en büyük yüz bölgesi kullanılır. Yüz bulunmayan veya okunamayan destekli görüntüler atlanır.

```text
dataset/
  VolunteerA/
	sample-01.jpg
	sample-02.jpg
  VolunteerB/
	sample-01.jpg
	sample-02.jpg
```

Etiket adları klasör adlarından alınır. Eğitim örnekleri uygulama belleğinde tutulur; kalıcı model dosyası oluşturulmaz.

## Temel özellikler

- Resim dosyasından yüz tespiti ve dikdörtgen çizimi
- İki fotoğrafı karşılaştırma, saklanan adla eşleşme sonucu ve yaklaşık benzerlik yüzdesi
- Kamera başlatma/durdurma ve çoklu yüz tespiti
- Kullanıcının yerel etiket klasörleriyle temel LBP benzerlik eşleştirmesi
- Tahmin etiketi ve yaklaşık benzerlik yüzdesi
- Eksik model, okunamayan görüntü ve kamera hatalarını uygulama içinde bildirme
- Görüntüleri yerel işleme; çevrimiçi servis veya uzaktaki kimlik kaynağı kullanmama

## Ekran görüntüleri

Teslimden önce uygulamayı çalıştırıp aşağıdaki iki gerçek ekran görüntüsünü ekleyin; örnek kişi görüntülerinde yalnızca izin alınmış gönüllüleri kullanın.

1. Ana pencere ve ilk seçilmiş görüntüde işaretlenmiş yüz: **TODO — ekran görüntüsünü buraya ekleyin.**
2. İki fotoğrafın karşılaştırma sonucu ve benzerlik yüzdesi: **TODO — ekran görüntüsünü buraya ekleyin.**

## Bilinen sınırlamalar ve geliştirme notları

- LBP eşleşme yüzdesi sezgisel bir benzerlik değeridir; istatistiksel güven skoru veya kimlik doğrulama değildir. `Unknown` eşiği de gösterim amaçlıdır.
- Sonuçlar ışık, yüz açısı, görüntü kalitesi ve örnek çeşitliliğinden etkilenir. Bu çalışma güvenlik, gözetim veya gerçek kişileri uzaktan tanıma için kullanılmamalıdır.
- Eğitim her başlatmada tekrarlanır; örnek görüntülerden yalnızca en büyük tespit edilen yüz kullanılır.
- Canlı kamera için varsayılan kamera indeksi `0` kullanılır. Haar Cascade modeli uygulama çıktısına kopyalanır ve kullanıcıdan ayrı seçim istenmez.

## Gizlilik ve güvenli kullanım

Yalnızca ders kapsamında, yerel ortamda ve açık rıza alınmış gönüllü örnekleri kullanın. Kamuya açık alanlarda izinsiz takip, gizlice görüntü toplama veya kişileri uzaktan izleme amacıyla kullanmayın. Yüz görüntülerini depoya eklemeyin veya GitHub'a göndermeyin; örnek klasörünü depo dışında tutun.

## Öğrenci bilgileri

- Adı-soyadı: **TODO — kendi adınızı yazın**
- Öğrenci numarası: **TODO — kendi numaranızı yazın**
