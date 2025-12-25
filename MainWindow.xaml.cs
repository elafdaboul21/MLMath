using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ImageProcessingML.Processing;
using ImageProcessingML.ML;

namespace ImageProcessingML
{
    public partial class MainWindow : Window
    {
        private BitmapImage? _originalBitmap;
        private System.Drawing.Bitmap? _originalImage;
        private System.Drawing.Bitmap? _processedImage;
        private readonly ImageProcessor _imageProcessor;
        private readonly MLImageAnalyzer _mlAnalyzer;

        public MainWindow()
        {
            InitializeComponent();
            _imageProcessor = new ImageProcessor();
            _mlAnalyzer = new MLImageAnalyzer();
            UpdateStatus("Uygulama hazır. Görüntü yükleyin.");
        }

        private void LoadImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _originalBitmap = new BitmapImage(new Uri(openFileDialog.FileName));
                    _originalImage = new System.Drawing.Bitmap(openFileDialog.FileName);
                    _processedImage = new System.Drawing.Bitmap(_originalImage);

                    OriginalImage.Source = _originalBitmap;
                    ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
                    
                    UpdateStatus($"Görüntü yüklendi: {Path.GetFileName(openFileDialog.FileName)}");
                    UpdateImageSize(_originalImage.Width, _originalImage.Height);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Görüntü yüklenirken hata oluştu: {ex.Message}", "Hata", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Grayscale_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _processedImage = _imageProcessor.ConvertToGrayscale(_originalImage);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Gri tonlama uygulandı.");
        }

        private void GaussianFilter_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _processedImage = _imageProcessor.ApplyGaussianFilter(_originalImage, 5);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Gauss filtresi uygulandı.");
        }

        private void EdgeDetection_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _processedImage = _imageProcessor.DetectEdges(_originalImage);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Kenar tespiti (Sobel) uygulandı.");
        }

        private void HistogramEqualization_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _processedImage = _imageProcessor.ApplyHistogramEqualization(_originalImage);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Histogram eşitleme uygulandı.");
        }

        private void NoiseReduction_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _processedImage = _imageProcessor.ReduceNoise(_originalImage);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Gürültü azaltma uygulandı.");
        }

        private async void MLAnalysis_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null)
            {
                System.Windows.MessageBox.Show("Lütfen önce bir görüntü yükleyin.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                UpdateStatus("ML analizi yapılıyor...");
                var analysis = await _mlAnalyzer.AnalyzeImage(_originalImage);
                
                var result = $"ML Analiz Sonuçları:\n\n" +
                           $"Ortalama Parlaklık: {analysis.AverageBrightness:F2}\n" +
                           $"Kontrast: {analysis.Contrast:F2}\n" +
                           $"Kenar Yoğunluğu: {analysis.EdgeDensity:F2}\n" +
                           $"Görüntü Karmaşıklığı: {analysis.Complexity:F2}\n" +
                           $"Tahmin Edilen Kategori: {analysis.PredictedCategory}";
                
                System.Windows.MessageBox.Show(result, "ML Analiz Sonuçları", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateStatus("ML analizi tamamlandı.");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"ML analizi sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("ML analizi başarısız.");
            }
        }

        private void ShowOriginal_Click(object sender, RoutedEventArgs e)
        {
            if (_originalImage == null) return;
            
            _processedImage = new System.Drawing.Bitmap(_originalImage);
            ProcessedImage.Source = ConvertBitmapToBitmapImage(_processedImage);
            UpdateStatus("Orijinal görüntü gösteriliyor.");
        }

        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            if (_processedImage == null)
            {
                System.Windows.MessageBox.Show("Kaydedilecek işlenmiş görüntü yok.", "Uyarı", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg|Bitmap Image (*.bmp)|*.bmp"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    _processedImage.Save(saveFileDialog.FileName);
                    UpdateStatus($"Görüntü kaydedildi: {Path.GetFileName(saveFileDialog.FileName)}");
                    System.Windows.MessageBox.Show("Görüntü başarıyla kaydedildi.", "Başarılı", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateStatus(string message)
        {
            StatusText.Text = message;
        }

        private void UpdateImageSize(int width, int height)
        {
            ImageSizeText.Text = $"{width} x {height}";
        }

        private BitmapImage ConvertBitmapToBitmapImage(System.Drawing.Bitmap bitmap)
        {
            using var memory = new MemoryStream();
            bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
            memory.Position = 0;

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = memory;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();
            bitmapImage.Freeze();

            return bitmapImage;
        }
    }
}

