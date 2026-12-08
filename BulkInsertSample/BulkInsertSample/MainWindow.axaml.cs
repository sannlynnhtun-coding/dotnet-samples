using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BulkInsertSample;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void AdoNetBulk_Click(object? sender, RoutedEventArgs e) => await RunBulkAsync(true);
    private async void DapperBulk_Click(object? sender, RoutedEventArgs e) => await RunBulkAsync(false);

    private async Task RunBulkAsync(bool useAdoNet)
    {
        var connStr = ConnectionStringBox.Text?.Trim();
        if (string.IsNullOrEmpty(connStr))
        {
            StatusText.Text = "Please enter a connection string.";
            return;
        }

        int count = (int)(RowCountBox.Value ?? 1000);
        StatusText.Text = $"Generating {count} rows...";

        var products = GenerateProducts(count);

        try
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (useAdoNet)
                await BulkInsertService.BulkInsertAdoNetAsync(products, connStr);
            else
                await BulkInsertService.BulkInsertDapperAsync(products, connStr);
            sw.Stop();

            StatusText.Text = $"Successfully inserted {count} rows in {sw.ElapsedMilliseconds} ms using {(useAdoNet ? "ADO.NET SqlBulkCopy" : "Dapper + SqlBulkCopy")}.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private static List<Product> GenerateProducts(int count)
    {
        var list = new List<Product>(count);
        for (int i = 1; i <= count; i++)
        {
            list.Add(new Product
            {
                Id = i,
                Name = $"Product {i}",
                Price = 10.99m + (i % 100),
                CreatedAt = DateTime.UtcNow
            });
        }
        return list;
    }
}
