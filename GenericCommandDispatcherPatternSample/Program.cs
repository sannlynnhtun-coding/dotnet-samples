namespace LoyaltyPointConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Loyalty Point System Console Demo ===\n");

        // Create the service (enabled by default)
        var loyaltyService = new LoyaltyPointSystemService(isEnableService: true);
        var checkoutService = new CheckoutService(loyaltyService);

        // Demo 1: Existing user
        await checkoutService.CheckoutAsync("user-001", 250);

        // Demo 2: Another user
        await checkoutService.CheckoutAsync("user-002", 100);

        // Demo 3: New user
        await checkoutService.CheckoutAsync("user-999", 50);

        // Demo 4: Service disabled
        Console.WriteLine("\n--- Testing with service disabled ---");
        var disabledService = new LoyaltyPointSystemService(isEnableService: false);
        var disabledCheckout = new CheckoutService(disabledService);
        await disabledCheckout.CheckoutAsync("user-001", 10);

        Console.WriteLine("\n=== Demo finished ===");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
