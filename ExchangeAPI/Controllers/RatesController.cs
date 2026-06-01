// Handles exchange rate requests from the client
// Data comes from NBP API, no authorization required

using Microsoft.AspNetCore.Mvc;
using ExchangeAPI.Models;
using ExchangeAPI.Services;

namespace ExchangeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatesController : ControllerBase
{
    private readonly NbpService _nbp;
    public RatesController(NbpService nbp) => _nbp = nbp;

    [HttpGet]
    public async Task<ActionResult<List<RateDto>>> GetAll()
        => Ok(await _nbp.GetAllRatesAsync());

    [HttpGet("{code}")]
    public async Task<ActionResult<RateDto>> GetOne(string code)
    {
        var rate = await _nbp.GetRateAsync(code);
        if (rate is null) return NotFound($"Currency '{code}' not found.");
        return Ok(rate);
    }

    [HttpGet("{code}/history")]
    public async Task<ActionResult<List<RateDto>>> GetHistory(
        string code, [FromQuery] string from, [FromQuery] string to)
        => Ok(await _nbp.GetHistoricalAsync(code, from, to));
}
