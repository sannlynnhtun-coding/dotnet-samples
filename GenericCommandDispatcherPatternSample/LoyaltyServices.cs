using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace LoyaltyPointConsoleApp;

public class AddPointRequest
{
    public string UserId { get; set; } = string.Empty;
    public int Points { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class AddPointResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int NewBalance { get; set; }
}

public class ViewBalanceRequest
{
    public string UserId { get; set; } = string.Empty;
}

public class ViewBalanceResponse
{
    public string UserId { get; set; } = string.Empty;
    public int Balance { get; set; }
    public DateTime LastUpdated { get; set; }
}

public enum EnumLoyaltyPointSystemEndpointType
{
    None,
    AddPoint,
    ViewBalance
}

public class LoyaltyPointSystemService
{
    private readonly bool _isEnableService;
    private readonly HttpClient _client;

    // Simple in-memory store for demo (simulates the remote loyalty service)
    private static readonly Dictionary<string, int> _balances = new()
    {
        ["user-001"] = 1500,
        ["user-002"] = 3200
    };

    public LoyaltyPointSystemService(bool isEnableService = true)
    {
        _isEnableService = isEnableService;
        _client = new HttpClient
        {
            BaseAddress = new Uri("https://loyalty-api.example.com") // placeholder
        };
    }

    public async Task<TResponse?> ExecuteAsync<TRequest, TResponse>(
        EnumLoyaltyPointSystemEndpointType endpointType,
        TRequest request)
        where TResponse : class
    {
        if (!_isEnableService)
        {
            Console.WriteLine("[LoyaltyService] Service is disabled. Returning default.");
            return null;
        }

        // For this demo console app we simulate the remote API instead of making real HTTP calls
        // (replace the simulation block with real HttpClient calls when you have a backend)
        return endpointType switch
        {
            EnumLoyaltyPointSystemEndpointType.AddPoint => await SimulateAddPointAsync(request as AddPointRequest) as TResponse,
            EnumLoyaltyPointSystemEndpointType.ViewBalance => await SimulateViewBalanceAsync(request as ViewBalanceRequest) as TResponse,
            _ => throw new ArgumentException("Invalid endpoint", nameof(endpointType))
        };
    }

    private async Task<AddPointResponse?> SimulateAddPointAsync(AddPointRequest? req)
    {
        await Task.Delay(200); // simulate network latency

        if (req == null || string.IsNullOrWhiteSpace(req.UserId))
            return new AddPointResponse { Success = false, Message = "Invalid request" };

        if (!_balances.ContainsKey(req.UserId))
            _balances[req.UserId] = 0;

        _balances[req.UserId] += req.Points;

        return new AddPointResponse
        {
            Success = true,
            Message = $"Added {req.Points} points ({req.Reason})",
            NewBalance = _balances[req.UserId]
        };
    }

    private async Task<ViewBalanceResponse?> SimulateViewBalanceAsync(ViewBalanceRequest? req)
    {
        await Task.Delay(150);

        if (req == null || string.IsNullOrWhiteSpace(req.UserId))
            return null;

        var balance = _balances.TryGetValue(req.UserId, out var b) ? b : 0;

        return new ViewBalanceResponse
        {
            UserId = req.UserId,
            Balance = balance,
            LastUpdated = DateTime.UtcNow
        };
    }
}

public class CheckoutService
{
    private readonly LoyaltyPointSystemService _loyaltyService;

    public CheckoutService(LoyaltyPointSystemService loyaltyService)
    {
        _loyaltyService = loyaltyService;
    }

    public async Task CheckoutAsync(string userId, int orderPoints)
    {
        Console.WriteLine($"\n--- Checkout for user {userId} (earning {orderPoints} points) ---");

        // 1. Add points for the purchase
        var addResult = await _loyaltyService.ExecuteAsync<AddPointRequest, AddPointResponse>(
            EnumLoyaltyPointSystemEndpointType.AddPoint,
            new AddPointRequest
            {
                UserId = userId,
                Points = orderPoints,
                Reason = "Purchase reward"
            });

        if (addResult?.Success == true)
        {
            Console.WriteLine($"Add points: {addResult.Message}");
            Console.WriteLine($"New balance: {addResult.NewBalance}");
        }
        else
        {
            Console.WriteLine("Failed to add points.");
        }

        // 2. View current balance
        var balanceResult = await _loyaltyService.ExecuteAsync<ViewBalanceRequest, ViewBalanceResponse>(
            EnumLoyaltyPointSystemEndpointType.ViewBalance,
            new ViewBalanceRequest { UserId = userId });

        if (balanceResult != null)
        {
            Console.WriteLine($"Current balance: {balanceResult.Balance} (as of {balanceResult.LastUpdated:yyyy-MM-dd HH:mm:ss} UTC)");
        }
    }
}
