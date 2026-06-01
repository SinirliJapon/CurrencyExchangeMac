// Manages user registration, login and account balance
// Passwords are stored as SHA-256 hashes

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExchangeAPI.Data;
using ExchangeAPI.Models;

namespace ExchangeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ExchangeDbContext _db;
    public UsersController(ExchangeDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return BadRequest("Username already taken.");
        var user = new User { Username = req.Username, PasswordHash = req.PasswordHash, Email = req.Email, CreatedAt = DateTime.UtcNow };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        // create default PLN wallet for new user
        _db.Wallets.Add(new Wallet { UserId = user.UserId, CurrencyCode = "PLN", Amount = 0 });
        await _db.SaveChangesAsync();
        return Ok(new UserDto(user.UserId, user.Username, user.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Username == req.Username && u.PasswordHash == req.PasswordHash);
        if (user is null) return Unauthorized("Invalid credentials.");
        return Ok(new UserDto(user.UserId, user.Username, user.Email));
    }

    [HttpGet("{id}/balance")]
    public async Task<ActionResult<BalanceDto>> GetBalance(int id)
    {
        var wallets = await _db.Wallets.Where(w => w.UserId == id).ToListAsync();
        if (!wallets.Any()) return NotFound("User not found.");
        var pln = wallets.FirstOrDefault(w => w.CurrencyCode == "PLN")?.Amount ?? 0;
        var others = wallets.Where(w => w.CurrencyCode != "PLN").Select(w => new WalletDto(w.CurrencyCode, w.Amount)).ToList();
        return Ok(new BalanceDto(id, pln, others));
    }

    [HttpPost("{id}/topup")]
    public async Task<ActionResult> TopUp(int id, TopUpRequest req)
    {
        if (req.Amount <= 0) return BadRequest("Amount must be positive.");
        var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == id && w.CurrencyCode == "PLN");
        if (wallet is null) return NotFound("PLN wallet not found.");
        wallet.Amount += req.Amount;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Topped up {req.Amount} PLN. New balance: {wallet.Amount}" });
    }
}
