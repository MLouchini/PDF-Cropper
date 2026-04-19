namespace PDFCropper.Models
{
    public class PdfFile
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public CropRegion? CropRegion { get; set; }
        public string? OutputPath { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsSkipped { get; set; }

        public double AspectRatio => Height > 0 ? Width / Height : 0;

        public PdfFile(string filePath)
        {
            FilePath = filePath;
            FileName = System.IO.Path.GetFileName(filePath);
        }
    }
}
