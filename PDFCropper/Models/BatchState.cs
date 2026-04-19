namespace PDFCropper.Models
{
    public enum BatchMode
    {
        Single,
        Sequential,
        Uniform
    }

    public class BatchState
    {
        public List<PdfFile> Files { get; set; } = new();
        public int CurrentIndex { get; set; } = 0;
        public BatchMode Mode { get; set; } = BatchMode.Single;
        public CropRegion? UniformCrop { get; set; }
        public bool UniformCropOffered { get; set; } = false;

        public PdfFile? CurrentFile => CurrentIndex >= 0 && CurrentIndex < Files.Count ? Files[CurrentIndex] : null;

        public bool HasNext => CurrentIndex < Files.Count - 1;
        public bool HasPrevious => CurrentIndex > 0;

        public int Progress => Files.Count > 0 ? (int)((CurrentIndex + 1) / (double)Files.Count * 100) : 0;
        public string ProgressText => $"{CurrentIndex + 1} of {Files.Count}";

        public int ProcessedCount => Files.Count(f => f.IsProcessed);
        public int RemainingCount => Files.Count - ProcessedCount;
    }
}
