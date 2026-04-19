using Microsoft.Win32;

namespace PDFCropper.Helpers
{
    public static class FileDialogHelper
    {
        public static string? OpenPdfFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Select a PDF file",
                CheckFileExists = true,
                CheckPathExists = true
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public static List<string> OpenMultiplePdfFiles()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Select PDF files",
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = true
            };

            return dialog.ShowDialog() == true ? dialog.FileNames.ToList() : new List<string>();
        }

        public static string? SavePdfFile(string? defaultFileName = null)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save PDF file",
                FileName = defaultFileName
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public static string? SaveImageFile(string? defaultFileName = null)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "PNG files (*.png)|*.png|JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*",
                Title = "Save Image file",
                FileName = defaultFileName
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public static string? SelectFolder()
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Select output folder"
            };

            return dialog.ShowDialog() == true ? dialog.FolderName : null;
        }
    }
}
