using Microsoft.AspNetCore.Mvc;
using CoffeeApi.Services;

namespace CoffeeApi.Controllers;

[ApiController]
[Route("brew-coffee")]
public class CoffeeController : ControllerBase
{
    private readonly CoffeeService _service;

    public CoffeeController(CoffeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Brew()
    {
        var result = _service.BrewCoffee();

        if (result.statusCode == 200)
            return Ok(result.response);

        return StatusCode(result.statusCode);
    }
}