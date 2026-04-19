using PDFCropper.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PDFCropper.Controls
{
    public partial class CropSelectionOverlay : UserControl
    {
        private bool _isDragging;
        private bool _isResizing;
        private Point _startPoint;
        private Rect _startRect;
        private Rectangle? _activeHandle;

        public static readonly DependencyProperty CropRegionProperty =
            DependencyProperty.Register(nameof(CropRegion), typeof(CropRegion), typeof(CropSelectionOverlay),
                new PropertyMetadata(new CropRegion(0.1, 0.1, 0.8, 0.8), OnCropRegionChanged));

        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(CropSelectionOverlay),
                new PropertyMetadata(false));

        public CropRegion CropRegion
        {
            get => (CropRegion)GetValue(CropRegionProperty);
            set => SetValue(CropRegionProperty, value);
        }

        public bool IsReadOnly
        {
            get => (bool)GetValue(IsReadOnlyProperty);
            set => SetValue(IsReadOnlyProperty, value);
        }

        public event EventHandler<CropRegion>? CropRegionChanged;

        public CropSelectionOverlay()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SetupEventHandlers();
            UpdateVisuals();
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateVisuals();
        }

        private static void OnCropRegionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CropSelectionOverlay)d;
            control.UpdateVisuals();
        }

        private void SetupEventHandlers()
        {
            SelectionRect.MouseLeftButtonDown += OnSelectionMouseDown;
            SelectionRect.MouseMove += OnSelectionMouseMove;
            SelectionRect.MouseLeftButtonUp += OnSelectionMouseUp;

            TopLeftHandle.MouseLeftButtonDown += OnHandleMouseDown;
            TopRightHandle.MouseLeftButtonDown += OnHandleMouseDown;
            BottomLeftHandle.MouseLeftButtonDown += OnHandleMouseDown;
            BottomRightHandle.MouseLeftButtonDown += OnHandleMouseDown;
            TopHandle.MouseLeftButtonDown += OnHandleMouseDown;
            BottomHandle.MouseLeftButtonDown += OnHandleMouseDown;
            LeftHandle.MouseLeftButtonDown += OnHandleMouseDown;
            RightHandle.MouseLeftButtonDown += OnHandleMouseDown;

            MouseMove += OnGlobalMouseMove;
            MouseLeftButtonUp += OnGlobalMouseUp;
        }

        private void OnSelectionMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (IsReadOnly) return;

            _isDragging = true;
            _startPoint = e.GetPosition(SelectionCanvas);
            _startRect = GetSelectionRect();
            SelectionRect.CaptureMouse();
            e.Handled = true;
        }

        private void OnHandleMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (IsReadOnly) return;
            if (sender is not Rectangle handle) return;

            _isResizing = true;
            _activeHandle = handle;
            _startPoint = e.GetPosition(SelectionCanvas);
            _startRect = GetSelectionRect();
            handle.CaptureMouse();
            e.Handled = true;
        }

        private void OnSelectionMouseMove(object sender, MouseEventArgs e)
        {
        }

        private void OnGlobalMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging && !_isResizing) return;

            var point = e.GetPosition(SelectionCanvas);
            double offsetX = point.X - _startPoint.X;
            double offsetY = point.Y - _startPoint.Y;

            var newRect = _startRect;

            if (_isDragging)
            {
                newRect.X = Math.Max(0, Math.Min(_startRect.X + offsetX, SelectionCanvas.ActualWidth - _startRect.Width));
                newRect.Y = Math.Max(0, Math.Min(_startRect.Y + offsetY, SelectionCanvas.ActualHeight - _startRect.Height));
            }
            else if (_isResizing && _activeHandle != null)
            {
                if (_activeHandle == TopLeftHandle)
                {
                    newRect.X = Math.Max(0, _startRect.X + offsetX);
                    newRect.Y = Math.Max(0, _startRect.Y + offsetY);
                    newRect.Width = Math.Max(50, _startRect.Right - newRect.X);
                    newRect.Height = Math.Max(50, _startRect.Bottom - newRect.Y);
                }
                else if (_activeHandle == TopRightHandle)
                {
                    newRect.Y = Math.Max(0, _startRect.Y + offsetY);
                    newRect.Width = Math.Max(50, _startRect.Width + offsetX);
                    newRect.Height = Math.Max(50, _startRect.Bottom - newRect.Y);
                }
                else if (_activeHandle == BottomLeftHandle)
                {
                    newRect.X = Math.Max(0, _startRect.X + offsetX);
                    newRect.Width = Math.Max(50, _startRect.Right - newRect.X);
                    newRect.Height = Math.Max(50, _startRect.Height + offsetY);
                }
                else if (_activeHandle == BottomRightHandle)
                {
                    newRect.Width = Math.Max(50, _startRect.Width + offsetX);
                    newRect.Height = Math.Max(50, _startRect.Height + offsetY);
                }
                else if (_activeHandle == TopHandle)
                {
                    newRect.Y = Math.Max(0, _startRect.Y + offsetY);
                    newRect.Height = Math.Max(50, _startRect.Bottom - newRect.Y);
                }
                else if (_activeHandle == BottomHandle)
                {
                    newRect.Height = Math.Max(50, _startRect.Height + offsetY);
                }
                else if (_activeHandle == LeftHandle)
                {
                    newRect.X = Math.Max(0, _startRect.X + offsetX);
                    newRect.Width = Math.Max(50, _startRect.Right - newRect.X);
                }
                else if (_activeHandle == RightHandle)
                {
                    newRect.Width = Math.Max(50, _startRect.Width + offsetX);
                }

                newRect.X = Math.Max(0, Math.Min(newRect.X, SelectionCanvas.ActualWidth - 50));
                newRect.Y = Math.Max(0, Math.Min(newRect.Y, SelectionCanvas.ActualHeight - 50));
                newRect.Width = Math.Min(newRect.Width, SelectionCanvas.ActualWidth - newRect.X);
                newRect.Height = Math.Min(newRect.Height, SelectionCanvas.ActualHeight - newRect.Y);
            }

            SetSelectionRect(newRect);
            UpdateVisuals();

            var normalized = NormalizeRect(newRect);
            if (!normalized.Equals(CropRegion))
            {
                CropRegion = normalized;
                CropRegionChanged?.Invoke(this, normalized);
            }
        }

        private void OnSelectionMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            SelectionRect.ReleaseMouseCapture();
        }

        private void OnGlobalMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            _isResizing = false;

            if (_activeHandle != null)
            {
                _activeHandle.ReleaseMouseCapture();
                _activeHandle = null;
            }

            SelectionRect.ReleaseMouseCapture();
        }

        private Rect GetSelectionRect()
        {
            return new Rect(
                Canvas.GetLeft(SelectionRect),
                Canvas.GetTop(SelectionRect),
                SelectionRect.Width,
                SelectionRect.Height);
        }

        private void SetSelectionRect(Rect rect)
        {
            Canvas.SetLeft(SelectionRect, rect.X);
            Canvas.SetTop(SelectionRect, rect.Y);
            SelectionRect.Width = rect.Width;
            SelectionRect.Height = rect.Height;
        }

        private void UpdateVisuals()
        {
            if (SelectionCanvas.ActualWidth == 0 || SelectionCanvas.ActualHeight == 0) return;

            double x = CropRegion.X * SelectionCanvas.ActualWidth;
            double y = CropRegion.Y * SelectionCanvas.ActualHeight;
            double width = CropRegion.Width * SelectionCanvas.ActualWidth;
            double height = CropRegion.Height * SelectionCanvas.ActualHeight;

            SetSelectionRect(new Rect(x, y, width, height));

            Canvas.SetLeft(TopLeftHandle, x - 6);
            Canvas.SetTop(TopLeftHandle, y - 6);

            Canvas.SetLeft(TopRightHandle, x + width - 6);
            Canvas.SetTop(TopRightHandle, y - 6);

            Canvas.SetLeft(BottomLeftHandle, x - 6);
            Canvas.SetTop(BottomLeftHandle, y + height - 6);

            Canvas.SetLeft(BottomRightHandle, x + width - 6);
            Canvas.SetTop(BottomRightHandle, y + height - 6);

            Canvas.SetLeft(TopHandle, x + width / 2 - 6);
            Canvas.SetTop(TopHandle, y - 4);

            Canvas.SetLeft(BottomHandle, x + width / 2 - 6);
            Canvas.SetTop(BottomHandle, y + height - 4);

            Canvas.SetLeft(LeftHandle, x - 4);
            Canvas.SetTop(LeftHandle, y + height / 2 - 6);

            Canvas.SetLeft(RightHandle, x + width - 4);
            Canvas.SetTop(RightHandle, y + height / 2 - 6);

            UpdateOverlay(x, y, width, height);
        }

        private void UpdateOverlay(double x, double y, double w, double h)
        {
            var canvasW = SelectionCanvas.ActualWidth;
            var canvasH = SelectionCanvas.ActualHeight;

            var path = new PathGeometry();

            var rect = new RectangleGeometry(new Rect(0, 0, canvasW, canvasH));
            var hole = new RectangleGeometry(new Rect(x, y, w, h));

            path = Geometry.Combine(rect, hole, GeometryCombineMode.Exclude, null) as PathGeometry;

            if (OverlayGrid.Background is DrawingBrush brush)
            {
                brush.Drawing = new GeometryDrawing(
                    new SolidColorBrush(Color.FromArgb(0x60, 0, 0, 0)),
                    null,
                    path);
            }
            else
            {
                OverlayGrid.Background = new DrawingBrush(
                    new GeometryDrawing(
                        new SolidColorBrush(Color.FromArgb(0x60, 0, 0, 0)),
                        null,
                        path))
                {
                    Stretch = Stretch.None,
                    AlignmentX = AlignmentX.Left,
                    AlignmentY = AlignmentY.Top
                };
            }
        }

        private CropRegion NormalizeRect(Rect rect)
        {
            double canvasW = SelectionCanvas.ActualWidth;
            double canvasH = SelectionCanvas.ActualHeight;

            if (canvasW == 0 || canvasH == 0) return CropRegion;

            return new CropRegion(
                Math.Max(0, Math.Min(1, rect.X / canvasW)),
                Math.Max(0, Math.Min(1, rect.Y / canvasH)),
                Math.Max(0.01, Math.Min(1, rect.Width / canvasW)),
                Math.Max(0.01, Math.Min(1, rect.Height / canvasH)));
        }
    }
}
