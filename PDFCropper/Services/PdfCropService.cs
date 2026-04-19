using PDFCropper.Models;
using PdfSharpPdf = PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.IO;
using System.Drawing.Imaging;

namespace PDFCropper.Services
{
    public class PdfCropService
    {
        public async Task<bool> CropToPdfAsync(string inputPath, string outputPath, CropRegion cropRegion, int pageIndex = 0)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using var inputDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
                    var outputDocument = new PdfSharpPdf.PdfDocument();

                    var inputPage = inputDocument.Pages[pageIndex];
                    var outputPage = outputDocument.AddPage(inputPage);

                    var mediaBox = inputPage.MediaBox;
                    double pageWidth = mediaBox.Width;
                    double pageHeight = mediaBox.Height;

                    double cropX = cropRegion.X * pageWidth;
                    double cropY = cropRegion.Y * pageHeight;
                    double cropWidth = cropRegion.Width * pageWidth;
                    double cropHeight = cropRegion.Height * pageHeight;

                    // Clamp to page bounds in UI coordinates
                    cropX = Math.Max(0, Math.Min(cropX, pageWidth - 1));
                    cropY = Math.Max(0, Math.Min(cropY, pageHeight - 1));
                    cropWidth = Math.Max(1, Math.Min(cropWidth, pageWidth - cropX));
                    cropHeight = Math.Max(1, Math.Min(cropHeight, pageHeight - cropY));

                    // Convert to PDF coordinates (bottom-up Y)
                    double pdfLly = pageHeight - cropY - cropHeight;
                    double pdfUry = pageHeight - cropY;

                    pdfLly = Math.Max(0, Math.Min(pdfLly, pageHeight - 1));
                    pdfUry = Math.Max(1, Math.Min(pdfUry, pageHeight));

                    var newMediaBox = new PdfSharpPdf.PdfArray(inputDocument, new PdfSharpPdf.PdfItem[]
                    {
                        new PdfSharpPdf.PdfReal(cropX),
                        new PdfSharpPdf.PdfReal(pdfLly),
                        new PdfSharpPdf.PdfReal(cropX + cropWidth),
                        new PdfSharpPdf.PdfReal(pdfUry)
                    });
                    outputPage.Elements.SetValue("/MediaBox", newMediaBox);
                    outputPage.Elements.SetValue("/CropBox", newMediaBox.Clone());

                    outputDocument.Save(outputPath);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"PDF crop error: {ex.Message}");
                    return false;
                }
            });
        }

        public async Task<bool> CropToImageAsync(string inputPath, string outputPath, CropRegion cropRegion, int dpi = 300, int pageIndex = 0)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using var document = global::PdfiumViewer.PdfDocument.Load(inputPath);
                    var pageSize = document.PageSizes[pageIndex];

                    int fullWidth = (int)(pageSize.Width * dpi / 72);
                    int fullHeight = (int)(pageSize.Height * dpi / 72);

                    using var fullBitmap = document.Render(pageIndex, fullWidth, fullHeight, dpi, dpi, global::PdfiumViewer.PdfRenderFlags.None);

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
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                        g.DrawImage(fullBitmap,
                            new System.Drawing.Rectangle(0, 0, cropWidth, cropHeight),
                            new System.Drawing.Rectangle(cropX, cropY, cropWidth, cropHeight),
                            System.Drawing.GraphicsUnit.Pixel);
                    }

                    var format = outputPath.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                 outputPath.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                        ? ImageFormat.Jpeg
                        : ImageFormat.Png;

                    croppedBitmap.Save(outputPath, format);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Image export error: {ex.Message}");
                    return false;
                }
            });
        }

        public async Task<List<bool>> BatchCropAsync(List<PdfFile> files, string outputFolder, bool asImages = false, int dpi = 300)
        {
            var results = new List<bool>();

            foreach (var file in files)
            {
                if (file.CropRegion == null || !file.CropRegion.IsValid())
                {
                    results.Add(false);
                    continue;
                }

                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
                var outputPath = asImages
                    ? Path.Combine(outputFolder, $"{fileNameWithoutExt}_cropped.png")
                    : Path.Combine(outputFolder, $"{fileNameWithoutExt}_cropped.pdf");

                bool success = asImages
                    ? await CropToImageAsync(file.FilePath, outputPath, file.CropRegion, dpi)
                    : await CropToPdfAsync(file.FilePath, outputPath, file.CropRegion);

                if (success)
                {
                    file.OutputPath = outputPath;
                    file.IsProcessed = true;
                }

                results.Add(success);
            }

            return results;
        }
    }
}
