using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Threading.Tasks;

namespace FileTypeDetector;

public partial class MainWindow : Window
{
    private byte[]? _fileBytes;
    private string? _fileName;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Browse_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select file",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("All supported") { Patterns = new[] { "*.pdf", "*.jpg", "*.jpeg", "*.png", "*.xls", "*.xlsx" } },
                new FilePickerFileType("All files") { Patterns = new[] { "*.*" } }
            }
        });

        if (files.Count == 0) return;

        var file = files[0];
        _fileName = file.Name;
        FileNameText.Text = _fileName;

        await using var stream = await file.OpenReadAsync();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        _fileBytes = ms.ToArray();

        ResultText.Text = $"Loaded {_fileBytes.Length} bytes from {_fileName}";
    }

    private void CheckPdf_Click(object? sender, RoutedEventArgs e) => Check("PDF", FileTypeExtensions.IsPdf);
    private void CheckJpg_Click(object? sender, RoutedEventArgs e) => Check("JPG", FileTypeExtensions.IsJpg);
    private void CheckPng_Click(object? sender, RoutedEventArgs e) => Check("PNG", FileTypeExtensions.IsPng);
    private void CheckXls_Click(object? sender, RoutedEventArgs e) => Check("XLS", FileTypeExtensions.IsXls);
    private void CheckXlsx_Click(object? sender, RoutedEventArgs e) => Check("XLSX", FileTypeExtensions.IsXlsx);

    private void Check(string type, Func<byte[], bool> checker)
    {
        if (_fileBytes == null)
        {
            ResultText.Text = "Please select a file first.";
            return;
        }

        bool valid = checker(_fileBytes);
        ResultText.Text = valid
            ? $"✓ {_fileName} is a valid {type} file."
            : $"✗ {_fileName} is NOT a valid {type} file.";
    }
}
