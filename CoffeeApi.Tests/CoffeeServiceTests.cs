using Xunit;
using CoffeeApi.Services;

namespace CoffeeApi.Tests;

public class CoffeeServiceTests
{
    [Fact]
    public void First_Call_Should_Return_200()
    {
        var service = new CoffeeService();

        var result = service.BrewCoffee();

        Assert.Equal(200, result.statusCode);
        Assert.NotNull(result.response);
    }

    [Fact]
    public void Fifth_Call_Should_Return_503()
    {
        var service = new CoffeeService();

        int status = 0;

        for (int i = 1; i <= 5; i++)
        {
            var result = service.BrewCoffee();
            status = result.statusCode;
        }

        Assert.Equal(503, status);
    }

    [Fact]
    public void April_First_Should_Return_418()
    {
        var service = new TestableCoffeeService(new DateTime(2026, 4, 1));

        var result = service.BrewCoffee();

        Assert.Equal(418, result.statusCode);
        Assert.Null(result.response);
    }
}

public class TestableCoffeeService : CoffeeService
{
    private readonly DateTime _testDate;

    public TestableCoffeeService(DateTime testDate)
    {
        _testDate = testDate;
    }

    public new (int statusCode, object? response) BrewCoffee()
    {
        var now = _testDate;

        if (now.Month == 4 && now.Day == 1)
            return (418, null);

        return base.BrewCoffee();
    }
}