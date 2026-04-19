using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PDFCropper.Helpers;
using PDFCropper.Models;
using PDFCropper.Services;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace PDFCropper.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly PdfRenderService _renderService;
        private readonly PdfCropService _cropService;
        private BatchState _batchState = new();

        [ObservableProperty]
        private object? _currentView;

        [ObservableProperty]
        private string _windowTitle = "PDF Cropper";

        [ObservableProperty]
        private bool _isWelcomeView = true;

        [ObservableProperty]
        private bool _isCropperView;

        [ObservableProperty]
        private BitmapSource? _currentPageImage;

        [ObservableProperty]
        private PdfFile? _currentFile;

        [ObservableProperty]
        private ObservableCollection<PdfFile> _files = new();

        [ObservableProperty]
        private CropRegion _currentCrop = new(0.1, 0.1, 0.8, 0.8);

        [ObservableProperty]
        private double _zoomLevel = 1.0;

        [ObservableProperty]
        private double _viewportWidth = 800;

        [ObservableProperty]
        private double _viewportHeight = 600;

        [ObservableProperty]
        private string _progressText = "";

        [ObservableProperty]
        private bool _canGoNext;

        [ObservableProperty]
        private bool _canGoPrevious;

        [ObservableProperty]
        private bool _isBatchMode;

        [ObservableProperty]
        private bool _showUniformApplyOption;

        [ObservableProperty]
        private string _statusMessage = "Ready";

        public MainViewModel()
        {
            _renderService = new PdfRenderService();
            _cropService = new PdfCropService();

            ShowWelcomeView();
        }

        [RelayCommand]
        private void ShowWelcomeView()
        {
            CurrentView = new Views.WelcomeView { DataContext = this };
            IsWelcomeView = true;
            IsCropperView = false;
            WindowTitle = "PDF Cropper";
        }

        [RelayCommand]
        private async Task OpenSinglePdf()
        {
            var filePath = FileDialogHelper.OpenPdfFile();
            if (filePath == null) return;

            var pdfInfo = await _renderService.LoadPdfInfoAsync(filePath);
            if (pdfInfo == null)
            {
                StatusMessage = "Failed to load PDF";
                return;
            }

            _batchState = new BatchState
            {
                Files = new List<PdfFile> { pdfInfo },
                CurrentIndex = 0,
                Mode = BatchMode.Single
            };

            Files = new ObservableCollection<PdfFile>(_batchState.Files);
            await LoadCurrentFile();
            ShowCropperView();
        }

        [RelayCommand]
        private async Task OpenMultiplePdfs()
        {
            var filePaths = FileDialogHelper.OpenMultiplePdfFiles();
            if (filePaths.Count == 0) return;

            var loadedFiles = new List<PdfFile>();
            StatusMessage = "Loading PDFs...";

            foreach (var path in filePaths)
            {
                var pdfInfo = await _renderService.LoadPdfInfoAsync(path);
                if (pdfInfo != null)
                {
                    loadedFiles.Add(pdfInfo);
                }
            }

            if (loadedFiles.Count == 0)
            {
                StatusMessage = "No valid PDFs loaded";
                return;
            }

            _batchState = new BatchState
            {
                Files = loadedFiles,
                CurrentIndex = 0,
                Mode = BatchMode.Sequential
            };

            Files = new ObservableCollection<PdfFile>(_batchState.Files);
            IsBatchMode = true;
            await LoadCurrentFile();
            ShowCropperView();
        }

        [RelayCommand]
        private async Task OpenMultiplePdfsUniform()
        {
            var filePaths = FileDialogHelper.OpenMultiplePdfFiles();
            if (filePaths.Count == 0) return;

            var loadedFiles = new List<PdfFile>();
            StatusMessage = "Loading PDFs...";

            foreach (var path in filePaths)
            {
                var pdfInfo = await _renderService.LoadPdfInfoAsync(path);
                if (pdfInfo != null)
                {
                    loadedFiles.Add(pdfInfo);
                }
            }

            if (loadedFiles.Count == 0)
            {
                StatusMessage = "No valid PDFs loaded";
                return;
            }

            if (!AspectRatioChecker.AllFilesHaveSimilarRatios(loadedFiles, 0.05))
            {
                var (minRatio, maxRatio) = AspectRatioChecker.GetRatioRange(loadedFiles);
                StatusMessage = $"Warning: PDFs have different aspect ratios ({minRatio:F2} - {maxRatio:F2})";
            }

            _batchState = new BatchState
            {
                Files = loadedFiles,
                CurrentIndex = 0,
                Mode = BatchMode.Uniform
            };

            Files = new ObservableCollection<PdfFile>(_batchState.Files);
            IsBatchMode = true;
            await LoadCurrentFile();
            ShowCropperView();
        }

        private async Task LoadCurrentFile()
        {
            // Dispose old image immediately to free memory
            CurrentPageImage = null;

            CurrentFile = _batchState.CurrentFile;
            if (CurrentFile == null) return;

            _renderService.LoadDocument(CurrentFile.FilePath);

            // Auto-fit zoom to show entire page
            var (pageWidth, pageHeight) = _renderService.GetPageSize(0);
            double zoomX = (ViewportWidth - 80) / (pageWidth * 150 / 72);
            double zoomY = (ViewportHeight - 80) / (pageHeight * 150 / 72);
            ZoomLevel = Math.Max(0.5, Math.Min(1.0, Math.Min(zoomX, zoomY)));

            CurrentPageImage = _renderService.RenderPage(0, 150, ZoomLevel);

            if (CurrentFile.CropRegion != null)
            {
                CurrentCrop = CurrentFile.CropRegion.Clone();
            }
            else
            {
                CurrentCrop = new CropRegion(0.1, 0.1, 0.8, 0.8);
            }

            UpdateNavigationState();
            ProgressText = _batchState.Mode != BatchMode.Single ? _batchState.ProgressText : "";
            WindowTitle = $"PDF Cropper - {CurrentFile.FileName}";
        }

        private void ShowCropperView()
        {
            CurrentView = new Views.CropperView { DataContext = this };
            IsWelcomeView = false;
            IsCropperView = true;
        }

        private void UpdateNavigationState()
        {
            CanGoNext = _batchState.HasNext;
            CanGoPrevious = _batchState.HasPrevious;

            if (_batchState.Mode == BatchMode.Uniform &&
                _batchState.CurrentIndex == 0 &&
                _batchState.Files.Count > 1 &&
                !_batchState.UniformCropOffered)
            {
                ShowUniformApplyOption = AspectRatioChecker.AllFilesHaveSimilarRatios(_batchState.Files, 0.05);
            }
            else
            {
                ShowUniformApplyOption = false;
            }
        }

        [RelayCommand]
        private async Task NextFile()
        {
            if (CurrentFile != null)
            {
                CurrentFile.CropRegion = CurrentCrop.Clone();
            }

            if (_batchState.Mode == BatchMode.Uniform &&
                _batchState.CurrentIndex == 0 &&
                ShowUniformApplyOption)
            {
                return;
            }

            if (_batchState.HasNext)
            {
                _batchState.CurrentIndex++;
                await LoadCurrentFile();
            }
        }

        [RelayCommand]
        private async Task PreviousFile()
        {
            if (_batchState.HasPrevious)
            {
                _batchState.CurrentIndex--;
                await LoadCurrentFile();
            }
        }

        [RelayCommand]
        private void ApplyCropToAll()
        {
            _batchState.UniformCrop = CurrentCrop.Clone();
            _batchState.UniformCropOffered = true;

            foreach (var file in _batchState.Files)
            {
                file.CropRegion = _batchState.UniformCrop.Clone();
            }

            ShowUniformApplyOption = false;
            StatusMessage = "Crop applied to all files";
        }

        [RelayCommand]
        private void SkipApplyToAll()
        {
            _batchState.UniformCropOffered = true;
            ShowUniformApplyOption = false;
        }

        [RelayCommand]
        private async Task SaveCurrentAsPdf()
        {
            if (CurrentFile == null || !CurrentCrop.IsValid()) return;

            var savePath = FileDialogHelper.SavePdfFile($"{System.IO.Path.GetFileNameWithoutExtension(CurrentFile.FileName)}_cropped");
            if (savePath == null) return;

            StatusMessage = "Saving...";
            var success = await _cropService.CropToPdfAsync(CurrentFile.FilePath, savePath, CurrentCrop);
            StatusMessage = success ? "Saved successfully" : "Failed to save";
        }

        [RelayCommand]
        private async Task SaveCurrentAsImage()
        {
            if (CurrentFile == null || !CurrentCrop.IsValid()) return;

            var savePath = FileDialogHelper.SaveImageFile($"{System.IO.Path.GetFileNameWithoutExtension(CurrentFile.FileName)}_cropped");
            if (savePath == null) return;

            StatusMessage = "Saving...";
            var success = await _cropService.CropToImageAsync(CurrentFile.FilePath, savePath, CurrentCrop, 300);
            StatusMessage = success ? "Saved successfully" : "Failed to save";
        }

        [RelayCommand]
        private async Task SaveAllAsPdf()
        {
            if (_batchState.Files.Count == 0) return;

            var folder = FileDialogHelper.SelectFolder();
            if (folder == null) return;

            if (CurrentFile != null && CurrentFile.CropRegion == null)
            {
                CurrentFile.CropRegion = CurrentCrop.Clone();
            }

            StatusMessage = "Processing batch...";
            var results = await _cropService.BatchCropAsync(_batchState.Files, folder, false);
            var successCount = results.Count(r => r);
            StatusMessage = $"Saved {successCount} of {results.Count} files";
        }

        [RelayCommand]
        private async Task SaveAllAsImage()
        {
            if (_batchState.Files.Count == 0) return;

            var folder = FileDialogHelper.SelectFolder();
            if (folder == null) return;

            if (CurrentFile != null && CurrentFile.CropRegion == null)
            {
                CurrentFile.CropRegion = CurrentCrop.Clone();
            }

            StatusMessage = "Processing batch...";
            var results = await _cropService.BatchCropAsync(_batchState.Files, folder, true, 300);
            var successCount = results.Count(r => r);
            StatusMessage = $"Saved {successCount} of {results.Count} files";
        }

        [RelayCommand]
        private void ZoomIn()
        {
            ZoomLevel = Math.Min(ZoomLevel + 0.25, 3.0);
            if (CurrentFile != null)
            {
                CurrentPageImage = _renderService.RenderPage(0, 150, ZoomLevel);
            }
        }

        [RelayCommand]
        private void ZoomOut()
        {
            ZoomLevel = Math.Max(ZoomLevel - 0.25, 0.5);
            if (CurrentFile != null)
            {
                CurrentPageImage = _renderService.RenderPage(0, 150, ZoomLevel);
            }
        }

        [RelayCommand]
        private void ResetZoom()
        {
            ZoomLevel = 1.0;
            if (CurrentFile != null)
            {
                CurrentPageImage = _renderService.RenderPage(0, 150, ZoomLevel);
            }
        }
    }
}
