namespace ExchangeAPI.Models;

public record RateDto
{
    public string Code { get; init; } = "";
    public string Name { get; init; } = "";
    public decimal Bid  { get; init; }
    public decimal Ask  { get; init; }
    public decimal Mid  { get; init; }
    public string Date  { get; init; } = "";
}

public record RegisterRequest(string Username, string PasswordHash, string Email);
public record LoginRequest(string Username, string PasswordHash);
public record UserDto(int UserId, string Username, string Email);
public record BalanceDto(int UserId, decimal Pln, List<WalletDto> Wallets);
public record WalletDto(string CurrencyCode, decimal Amount);
public record TopUpRequest(decimal Amount);
public record TradeRequest(string CurrencyCode, decimal Amount);
public record TransactionDto(
    int TransactionId, string Type, string CurrencyCode,
    decimal Amount, decimal Rate, decimal PlnEquivalent, DateTime Timestamp);
