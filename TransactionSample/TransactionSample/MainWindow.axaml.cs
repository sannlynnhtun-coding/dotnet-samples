using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Threading.Tasks;

namespace TransactionSample;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void AdoNetTx_Click(object? sender, RoutedEventArgs e)
        => await RunAsync(() => TransactionService.AdoNetTransactionAsync(ConnectionStringBox.Text ?? ""));

    private async void DapperTx_Click(object? sender, RoutedEventArgs e)
        => await RunAsync(() => TransactionService.DapperTransactionAsync(ConnectionStringBox.Text ?? ""));

    private async void EfCoreTx_Click(object? sender, RoutedEventArgs e)
        => await RunAsync(() => TransactionService.EfCoreTransactionAsync(ConnectionStringBox.Text ?? ""));

    private async Task RunAsync(Func<Task> action)
    {
        var conn = ConnectionStringBox.Text?.Trim();
        if (string.IsNullOrEmpty(conn))
        {
            StatusText.Text = "Enter a connection string first.";
            return;
        }

        StatusText.Text = "Running transaction...";
        try
        {
            await action();
            StatusText.Text = "Transaction completed successfully (committed).";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Transaction failed / rolled back: {ex.Message}";
        }
    }
}
