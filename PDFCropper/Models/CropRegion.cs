namespace PDFCropper.Models
{
    public class CropRegion
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public CropRegion() { }

        public CropRegion(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public bool IsValid()
        {
            return Width > 0 && Height > 0 && X >= 0 && Y >= 0;
        }

        public CropRegion Clone()
        {
            return new CropRegion(X, Y, Width, Height);
        }
    }
}
