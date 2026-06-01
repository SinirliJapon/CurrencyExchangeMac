// Handles buy and sell operations for foreign currencies
// Buy uses Ask rate, Sell uses Bid rate (same as real exchange offices)

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExchangeAPI.Data;
using ExchangeAPI.Models;
using ExchangeAPI.Services;

namespace ExchangeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ExchangeDbContext _db;
    private readonly NbpService _nbp;
    public TransactionsController(ExchangeDbContext db, NbpService nbp) { _db = db; _nbp = nbp; }

    [HttpPost("buy")]
    public async Task<ActionResult<TransactionDto>> Buy([FromQuery] int userId, TradeRequest req)
    {
        if (req.Amount <= 0) return BadRequest("Amount must be positive.");
        var rate = await _nbp.GetRateAsync(req.CurrencyCode);
        if (rate is null) return BadRequest($"Unknown currency: {req.CurrencyCode}");
        decimal plnNeeded = Math.Round(req.Amount * rate.Ask, 2); // total cost in PLN
        var plnWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId && w.CurrencyCode == "PLN");
        if (plnWallet is null || plnWallet.Amount < plnNeeded)
            return BadRequest($"Insufficient PLN. Required: {plnNeeded:F2} PLN.");
        plnWallet.Amount -= plnNeeded;
        var fxWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId && w.CurrencyCode == req.CurrencyCode);
        if (fxWallet is null) { fxWallet = new Wallet { UserId = userId, CurrencyCode = req.CurrencyCode, Amount = 0 }; _db.Wallets.Add(fxWallet); }
        fxWallet.Amount += req.Amount;
        var tx = new Transaction { UserId = userId, Type = "BUY", CurrencyCode = req.CurrencyCode, Amount = req.Amount, Rate = rate.Ask, PlnEquivalent = plnNeeded, Timestamp = DateTime.UtcNow };
        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
        return Ok(new TransactionDto(tx.TransactionId, tx.Type, tx.CurrencyCode, tx.Amount, tx.Rate, tx.PlnEquivalent, tx.Timestamp));
    }

    [HttpPost("sell")]
    public async Task<ActionResult<TransactionDto>> Sell([FromQuery] int userId, TradeRequest req)
    {
        if (req.Amount <= 0) return BadRequest("Amount must be positive.");
        var rate = await _nbp.GetRateAsync(req.CurrencyCode);
        if (rate is null) return BadRequest($"Unknown currency: {req.CurrencyCode}");
        decimal plnEarned = Math.Round(req.Amount * rate.Bid, 2);
        var fxWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId && w.CurrencyCode == req.CurrencyCode);
        if (fxWallet is null || fxWallet.Amount < req.Amount)
            return BadRequest($"Insufficient {req.CurrencyCode} balance.");
        fxWallet.Amount -= req.Amount;
        var plnWallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId && w.CurrencyCode == "PLN");
        if (plnWallet is null) { plnWallet = new Wallet { UserId = userId, CurrencyCode = "PLN", Amount = 0 }; _db.Wallets.Add(plnWallet); }
        plnWallet.Amount += plnEarned;
        var tx = new Transaction { UserId = userId, Type = "SELL", CurrencyCode = req.CurrencyCode, Amount = req.Amount, Rate = rate.Bid, PlnEquivalent = plnEarned, Timestamp = DateTime.UtcNow };
        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
        return Ok(new TransactionDto(tx.TransactionId, tx.Type, tx.CurrencyCode, tx.Amount, tx.Rate, tx.PlnEquivalent, tx.Timestamp));
    }

    [HttpGet]
    public async Task<ActionResult<List<TransactionDto>>> GetHistory([FromQuery] int userId)
    {
        var txs = await _db.Transactions.Where(t => t.UserId == userId).OrderByDescending(t => t.Timestamp)
            .Select(t => new TransactionDto(t.TransactionId, t.Type, t.CurrencyCode, t.Amount, t.Rate, t.PlnEquivalent, t.Timestamp))
            .ToListAsync();
        return Ok(txs);
    }
}
