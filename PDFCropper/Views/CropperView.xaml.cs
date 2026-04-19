using System.Windows;
using System.Windows.Controls;
using PDFCropper.ViewModels;

namespace PDFCropper.Views
{
    public partial class CropperView : UserControl
    {
        public CropperView()
        {
            InitializeComponent();
        }

        private void OnScrollViewerSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm && e.NewSize.Width > 0 && e.NewSize.Height > 0)
            {
                vm.ViewportWidth = e.NewSize.Width - 80; // Account for padding
                vm.ViewportHeight = e.NewSize.Height - 80;
            }
        }
    }
}
