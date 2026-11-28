# YMH219-FaceRecognition

## Proje ve amaç

Bu Windows masaüstü uygulaması, OpenCV kullanarak seçilen bir resimde veya kameradan alınan görüntüde yüzleri tespit eder. İsteğe bağlı olarak, kullanıcının seçtiği yerel ve izinli örneklerden iki veya daha fazla etiketi eğitir ve en yakın LBP histogram eşleşmesini yaklaşık benzerlik yüzdesiyle gösterir. Görüntüler ağ üzerinden gönderilmez.

## Kullanılan teknolojiler

- C# ve .NET 10 (`net10.0-windows`)
- Windows Forms
- OpenCvSharp4 4.10.0.20240616
- OpenCvSharp4.runtime.win 4.10.0.20240616
- Yüz tespiti için Haar Cascade; etiketleme demosu için 8 komşulu LBP histogramı ve ki-kare uzaklığı

## Kurulum ve çalıştırma

1. Windows'ta .NET 10 SDK'yı ve Visual Studio 2026'nın .NET masaüstü geliştirme bileşenlerini kurun.
2. `YMH219-FaceRecognition.slnx` dosyasını Visual Studio'da açıp NuGet paketlerinin geri yüklenmesini bekleyin.
3. OpenCV'nin `haarcascade_frontalface_default.xml` Haar Cascade modelini edinin. Model bu depoya dahil değildir.
4. Projeyi çalıştırın ve **Choose cascade XML** düğmesiyle model dosyasını seçin.
5. Yüz tespiti için **Choose image** düğmesiyle bir resim seçin veya **Start camera** düğmesini kullanın. Kamerayı bırakmak için **Stop camera** düğmesine basın.
6. Etiket tahmini için **Choose samples** ile aşağıdaki düzende hazırlanmış yerel örnek klasörünü seçin ve **Train labels** düğmesine basın. Eğitim her uygulama açılışında yeniden yapılır.

Kamera açılamazsa başka bir uygulamanın kamerayı kullanmadığını ve Windows kamera izinlerini kontrol edin. Cascade modeli yüklenemezse doğru XML dosyasını seçtiğinizi doğrulayın.

## Yerel örnek klasörü

Her alt klasör bir etikettir. En az iki etikette yüz bulunan görüntüler gerekir. Görüntü dosyaları BMP, JPEG, PNG veya TIFF olabilir. Her görüntüde bir yüz olması önerilir; birden fazla yüz varsa eğitimde en büyük yüz bölgesi kullanılır. Yüz bulunmayan veya okunamayan destekli görüntüler atlanır.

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
- Kamera başlatma/durdurma ve çoklu yüz tespiti
- Kullanıcının yerel etiket klasörleriyle temel LBP benzerlik eşleştirmesi
- Tahmin etiketi ve yaklaşık benzerlik yüzdesi
- Eksik model, okunamayan görüntü ve kamera hatalarını uygulama içinde bildirme
- Görüntüleri yerel işleme; çevrimiçi servis veya uzaktaki kimlik kaynağı kullanmama

## Ekran görüntüleri

Teslimden önce uygulamayı çalıştırıp aşağıdaki iki gerçek ekran görüntüsünü ekleyin; örnek kişi görüntülerinde yalnızca izin alınmış gönüllüleri kullanın.

1. Ana pencere ve seçilmiş bir görüntüde işaretlenmiş yüz: **TODO — ekran görüntüsünü buraya ekleyin.**
2. İki veya daha fazla yerel etiketle eğitim sonrası etiket ve benzerlik sonucu: **TODO — ekran görüntüsünü buraya ekleyin.**

## Bilinen sınırlamalar ve geliştirme notları

- LBP eşleşme yüzdesi sezgisel bir benzerlik değeridir; istatistiksel güven skoru veya kimlik doğrulama değildir. `Unknown` eşiği de gösterim amaçlıdır.
- Sonuçlar ışık, yüz açısı, görüntü kalitesi ve örnek çeşitliliğinden etkilenir. Bu çalışma güvenlik, gözetim veya gerçek kişileri uzaktan tanıma için kullanılmamalıdır.
- Eğitim her başlatmada tekrarlanır; örnek görüntülerden yalnızca en büyük tespit edilen yüz kullanılır.
- Canlı kamera için varsayılan kamera indeksi `0` kullanılır. Cascade XML modelini kullanıcı ayrıca seçmelidir.

## Gizlilik ve güvenli kullanım

Yalnızca ders kapsamında, yerel ortamda ve açık rıza alınmış gönüllü örnekleri kullanın. Kamuya açık alanlarda izinsiz takip, gizlice görüntü toplama veya kişileri uzaktan izleme amacıyla kullanmayın. Yüz görüntülerini depoya eklemeyin veya GitHub'a göndermeyin; örnek klasörünü depo dışında tutun.

## Öğrenci bilgileri

- Adı-soyadı: **TODO — kendi adınızı yazın**
- Öğrenci numarası: **TODO — kendi numaranızı yazın**
