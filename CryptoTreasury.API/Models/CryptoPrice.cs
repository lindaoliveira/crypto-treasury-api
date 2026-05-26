namespace CryptoTreasury.API.Models;

public class CryptoPrice
{
    public string Symbol { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public DateTime Timestamp { get; set; }

    public string Source { get; set; } = string.Empty;
}