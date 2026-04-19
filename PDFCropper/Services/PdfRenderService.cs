using PdfiumViewer;
using PDFCropper.Models;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;

namespace PDFCropper.Services
{
    public class PdfRenderService : IDisposable
    {
        private PdfDocument? _currentDocument;

        public void LoadDocument(string filePath)
        {
            Dispose();
            _currentDocument = PdfDocument.Load(filePath);
        }

        public void Dispose()
        {
            _currentDocument?.Dispose();
            _currentDocument = null;
        }

        public int GetPageCount()
        {
            return _currentDocument?.PageCount ?? 0;
        }

        public (double width, double height) GetPageSize(int pageIndex = 0)
        {
            if (_currentDocument == null) return (0, 0);

            var size = _currentDocument.PageSizes[pageIndex];
            return (size.Width, size.Height);
        }

        public BitmapSource? RenderPage(int pageIndex = 0, int dpi = 150, double scale = 1.0)
        {
            if (_currentDocument == null) return null;

            try
            {
                using var bitmap = _currentDocument.Render(
                    pageIndex,
                    (int)(_currentDocument.PageSizes[pageIndex].Width * dpi / 72 * scale),
                    (int)(_currentDocument.PageSizes[pageIndex].Height * dpi / 72 * scale),
                    dpi, dpi, global::PdfiumViewer.PdfRenderFlags.None);

                return ConvertToBitmapSource(bitmap);
            }
            catch
            {
                return null;
            }
        }

        public async Task<BitmapSource?> RenderPageAsync(int pageIndex = 0, int dpi = 150, double scale = 1.0)
        {
            return await Task.Run(() => RenderPage(pageIndex, dpi, scale));
        }

        public BitmapSource? RenderCroppedRegion(CropRegion cropRegion, int pageIndex = 0, int dpi = 150)
        {
            if (_currentDocument == null) return null;

            try
            {
                var pageSize = _currentDocument.PageSizes[pageIndex];
                int fullWidth = (int)(pageSize.Width * dpi / 72);
                int fullHeight = (int)(pageSize.Height * dpi / 72);

                using var fullBitmap = _currentDocument.Render(pageIndex, fullWidth, fullHeight, dpi, dpi, global::PdfiumViewer.PdfRenderFlags.None);

                int cropX = (int)(cropRegion.X * fullWidth);
                int cropY = (int)(cropRegion.Y * fullHeight);
                int cropWidth = (int)(cropRegion.Width * fullWidth);
                int cropHeight = (int)(cropRegion.Height * fullHeight);

                cropX = Math.Max(0, Math.Min(cropX, fullWidth - 1));
                cropY = Math.Max(0, Math.Min(cropY, fullHeight - 1));
                cropWidth = Math.Max(1, Math.Min(cropWidth, fullWidth - cropX));
                cropHeight = Math.Max(1, Math.Min(cropHeight, fullHeight - cropY));

                using var croppedBitmap = new System.Drawing.Bitmap(cropWidth, cropHeight);
                using (var g = System.Drawing.Graphics.FromImage(croppedBitmap))
                {
                    g.DrawImage(fullBitmap,
                        new System.Drawing.Rectangle(0, 0, cropWidth, cropHeight),
                        new System.Drawing.Rectangle(cropX, cropY, cropWidth, cropHeight),
                        System.Drawing.GraphicsUnit.Pixel);
                }

                return ConvertToBitmapSource(croppedBitmap);
            }
            catch
            {
                return null;
            }
        }

        public async Task<PdfFile?> LoadPdfInfoAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using var doc = PdfDocument.Load(filePath);
                    var size = doc.PageSizes[0];

                    return new PdfFile(filePath)
                    {
                        PageCount = doc.PageCount,
                        Width = size.Width,
                        Height = size.Height
                    };
                }
                catch
                {
                    return null;
                }
            });
        }

        private static BitmapSource ConvertToBitmapSource(System.Drawing.Image image)
        {
            using var ms = new MemoryStream();
            image.Save(ms, ImageFormat.Png);
            ms.Position = 0;

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.StreamSource = ms;
            bitmapImage.EndInit();
            bitmapImage.Freeze();

            return bitmapImage;
        }
    }
}
