using PDFCropper.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PDFCropper.Views
{
    public partial class WelcomeView : UserControl
    {
        public WelcomeView()
        {
            InitializeComponent();
        }

        private void OnSinglePdfClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                _ = vm.OpenSinglePdfCommand.ExecuteAsync(null);
            }
        }

        private void OnBatchClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                _ = vm.OpenMultiplePdfsCommand.ExecuteAsync(null);
            }
        }

        private void OnUniformClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                _ = vm.OpenMultiplePdfsUniformCommand.ExecuteAsync(null);
            }
        }
    }
}
