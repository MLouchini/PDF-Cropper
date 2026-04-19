using PDFCropper.Models;

namespace PDFCropper.Helpers
{
    public static class AspectRatioChecker
    {
        public static bool AreRatiosSimilar(double width1, double height1, double width2, double height2, double tolerance = 0.05)
        {
            if (height1 <= 0 || height2 <= 0) return false;

            double ratio1 = width1 / height1;
            double ratio2 = width2 / height2;

            double maxRatio = Math.Max(ratio1, ratio2);
            if (maxRatio == 0) return false;

            double difference = Math.Abs(ratio1 - ratio2);
            return difference / maxRatio <= tolerance;
        }

        public static bool AllFilesHaveSimilarRatios(List<PdfFile> files, double tolerance = 0.05)
        {
            if (files.Count < 2) return true;

            var first = files[0];
            if (first.AspectRatio == 0) return false;

            for (int i = 1; i < files.Count; i++)
            {
                if (!AreRatiosSimilar(first.Width, first.Height, files[i].Width, files[i].Height, tolerance))
                {
                    return false;
                }
            }

            return true;
        }

        public static (double minRatio, double maxRatio) GetRatioRange(List<PdfFile> files)
        {
            if (files.Count == 0) return (0, 0);

            var ratios = files.Select(f => f.AspectRatio).Where(r => r > 0).ToList();
            if (ratios.Count == 0) return (0, 0);

            return (ratios.Min(), ratios.Max());
        }
    }
}
