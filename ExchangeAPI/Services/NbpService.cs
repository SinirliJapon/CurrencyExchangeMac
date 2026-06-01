// Fetches exchange rates from the National Bank of Poland public API
// Uses Table C which provides both bid and ask prices

using System.Text.Json;
using ExchangeAPI.Models;

namespace ExchangeAPI.Services;

public class NbpService
{
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.nbp.pl/api/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    static NbpService() { _http.DefaultRequestHeaders.Add("Accept", "application/json"); }

    public async Task<RateDto?> GetRateAsync(string code)
    {
        try
        {
            var json = await _http.GetStringAsync($"exchangerates/rates/c/{code.ToUpper()}/?format=json");
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var rate = root.GetProperty("rates")[0];
            var bid = rate.GetProperty("bid").GetDecimal();
            var ask = rate.GetProperty("ask").GetDecimal();
            return new RateDto
            {
                Code = root.GetProperty("code").GetString()!,
                Name = root.GetProperty("currency").GetString()!,
                Bid  = bid, Ask = ask,
                Mid  = Math.Round((bid + ask) / 2, 4),
                Date = rate.GetProperty("effectiveDate").GetString()!
            };
        }
        catch { return null; }
    }

    public async Task<List<RateDto>> GetAllRatesAsync()
    {
        try
        {
            var json = await _http.GetStringAsync("exchangerates/tables/c/?format=json");
            using var doc = JsonDocument.Parse(json);
            var table = doc.RootElement[0];
            var date = table.GetProperty("effectiveDate").GetString()!;
            var list = new List<RateDto>();
            foreach (var r in table.GetProperty("rates").EnumerateArray())
            {
                var bid = r.GetProperty("bid").GetDecimal();
                var ask = r.GetProperty("ask").GetDecimal();
                list.Add(new RateDto { Code = r.GetProperty("code").GetString()!, Name = r.GetProperty("currency").GetString()!, Bid = bid, Ask = ask, Mid = Math.Round((bid + ask) / 2, 4), Date = date });
            }
            return list;
        }
        catch { return new List<RateDto>(); }
    }

    public async Task<List<RateDto>> GetHistoricalAsync(string code, string from, string to)
    {
        try
        {
            var json = await _http.GetStringAsync($"exchangerates/rates/c/{code.ToUpper()}/{from}/{to}/?format=json");
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var name = root.GetProperty("currency").GetString()!;
            var list = new List<RateDto>();
            foreach (var r in root.GetProperty("rates").EnumerateArray())
            {
                var bid = r.GetProperty("bid").GetDecimal();
                var ask = r.GetProperty("ask").GetDecimal();
                list.Add(new RateDto { Code = code.ToUpper(), Name = name, Bid = bid, Ask = ask, Mid = Math.Round((bid + ask) / 2, 4), Date = r.GetProperty("effectiveDate").GetString()! });
            }
            return list;
        }
        catch { return new List<RateDto>(); }
    }
}
