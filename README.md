# PDF Cropper
The easiest Windows desktop application for cropping PDF pages. Select a region on a page and export the cropped result as a PDF or image (PNG/JPEG). Supports batch processing, including applying the same crop to multiple PDFs, multi-page files, and runs locally without uploads.



Desktop tool for cropping PDF pages. Drag a box, save the cropped region as PDF or image. Handles multiple files if you need to batch process.

![Main interface](docs/main-interface.png)

## What it does

- Crop single or multiple PDFs visually
- Export as PDF (keeps vector/text) or PNG/JPEG (rasterized)
- Batch mode with uniform crop across similar-sized documents

## How it works

WPF app using:
- **PdfiumViewer** - render PDF pages
- **PdfSharp** - write cropped PDFs (sets MediaBox/CropBox)
- **System.Drawing** - rasterize to images

Crop regions stored as normalized coordinates (0-1 range). The math handles the coordinate flip between UI (top-down Y) and PDF (bottom-up Y).

## Build

```bash
dotnet build PDFCropper.sln
```

Requires .NET 6.0+, Windows only (WPF).

## Usage

1. Open PDF(s)
2. Drag crop box on preview
3. Export as PDF or image

![Welcome screen](docs/welcome-screen.png)

## Limitations

- Single page only - multi-page PDFs only show page 1
- Windows only - WPF dependency
- No rotation support - assumes upright pages

## Project description (for repo metadata)

Desktop PDF cropping tool with visual selection. Export cropped regions as PDF or high-resolution images. Batch processing support.
