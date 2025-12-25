# C# ile Makine Öğrenmesi Tabanlı Görüntü İşleme Uygulaması

Bu proje, C# ve WPF kullanılarak geliştirilen arayüzlü bir görüntü işleme uygulamasıdır. Uygulama, matematiksel yöntemler ve makine öğrenmesi teknikleriyle görüntü analizi ve işleme işlemlerini gerçekleştirir.

## Özellikler

### Görüntü İşleme İşlemleri
- **Gri Tonlama**: Renkli görüntüleri gri tonlamaya dönüştürme
- **Gauss Filtresi**: Görüntü yumuşatma ve gürültü azaltma
- **Kenar Tespiti**: Sobel operatörü ile kenar algılama
- **Histogram Eşitleme**: Kontrast iyileştirme
- **Gürültü Azaltma**: Median filtre ile gürültü temizleme

### Makine Öğrenmesi Analizi
- Ortalama parlaklık hesaplama
- Kontrast analizi (standart sapma)
- Kenar yoğunluğu hesaplama
- Görüntü karmaşıklığı analizi
- Kural tabanlı kategori tahmini

### Kullanıcı Arayüzü
- Çift panel görüntü görüntüleme (orijinal ve işlenmiş)
- Kolay kullanımlı toolbar
- Görüntü boyutu bilgisi
- Durum çubuğu

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows işletim sistemi
- Visual Studio 2022 veya Visual Studio Code (önerilir)

## Kurulum

1. Projeyi klonlayın veya indirin
2. Terminal/Command Prompt'ta proje dizinine gidin
3. Bağımlılıkları yükleyin:
   ```bash
   dotnet restore
   ```
4. Projeyi derleyin:
   ```bash
   dotnet build
   ```
5. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

1. **Görüntü Yükleme**: "Görüntü Yükle" butonuna tıklayarak bir görüntü dosyası seçin
2. **İşleme**: Toolbar'daki butonları kullanarak farklı görüntü işleme işlemlerini uygulayın
3. **ML Analiz**: "ML Analiz" butonuna tıklayarak görüntüyü analiz edin
4. **Kaydetme**: İşlenmiş görüntüyü "Kaydet" butonu ile kaydedin

## Desteklenen Görüntü Formatları

- JPEG (.jpg, .jpeg)
- PNG (.png)
- Bitmap (.bmp)

## Proje Yapısı

```
ImageProcessingML/
├── MainWindow.xaml          # Ana pencere arayüzü
├── MainWindow.xaml.cs       # Ana pencere kodları
├── App.xaml                 # Uygulama kaynakları
├── App.xaml.cs              # Uygulama başlangıç kodu
├── Processing/
│   └── ImageProcessor.cs    # Görüntü işleme algoritmaları
├── ML/
│   └── MLImageAnalyzer.cs   # ML analiz sınıfı
└── README.md                # Bu dosya
```

## Matematiksel Yöntemler

### Gri Tonlama
Luminance formülü: `Y = 0.299*R + 0.587*G + 0.114*B`

### Gauss Filtresi
2D Gauss fonksiyonu: `G(x,y) = (1/(2πσ²)) * e^(-(x²+y²)/(2σ²))`

### Sobel Operatörü
Kenar tespiti için gradient hesaplama:
- Gx = Sobel X kernel'i ile konvolüsyon
- Gy = Sobel Y kernel'i ile konvolüsyon
- Magnitude = √(Gx² + Gy²)

### Histogram Eşitleme
Kümülatif dağılım fonksiyonu (CDF) kullanarak kontrast iyileştirme

## Geliştirme Notları

- Uygulama performansı için büyük görüntülerde işlem süreleri artabilir
- ML analizi basit kural tabanlı bir yaklaşım kullanır
- Gelecekte gerçek ML.NET modelleri entegre edilebilir

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## Yazar

ML Math Image Processing Project


