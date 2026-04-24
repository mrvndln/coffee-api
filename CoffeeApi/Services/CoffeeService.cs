namespace CoffeeApi.Services;

public class CoffeeService
{
    private int _count = 0;

    public (int statusCode, object? response) BrewCoffee()
    {
        var now = DateTime.Now;

        // Rule #3: April 1 → 418
        if (now.Month == 4 && now.Day == 1)
            return (418, null);

        _count++;

        // Rule #2: Every 5th call → 503
        if (_count % 5 == 0)
            return (503, null);

        // Rule #1: Normal response
        return (200, new
        {
            message = "Your piping hot coffee is ready",
            prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
        });
    }
}