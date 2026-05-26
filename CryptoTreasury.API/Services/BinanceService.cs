using System.Text.Json;
using CryptoTreasury.API.Models;

namespace CryptoTreasury.API.Services;

public interface IBinanceService
{
    Task<CryptoPrice?> GetPriceAsync(string symbol);
    Task<List<CryptoPrice>> GetMultiplePricesAsync(List<string> symbols);
}

public class BinanceService : IBinanceService
{
    private readonly HttpClient _httpClient;
    private const string BINANCE_API_URL = "https://api.binance.com/api/v3";
    
    public BinanceService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<CryptoPrice?> GetPriceAsync(string symbol)
    {
        try
        {

            var binanceSymbol = $"{symbol.ToUpper()}USDT";

            var url = $"{BINANCE_API_URL}/ticker/price?symbol={binanceSymbol}";
            var response = await _httpClient.GetStringAsync(url);

            var binanceData = JsonSerializer.Deserialize<BinanceTickerResponse>(response);
            
            if (binanceData == null) return null;
            
            return new CryptoPrice
            {
                Symbol = symbol.ToUpper(),
                Price = decimal.Parse(binanceData.price),
                Timestamp = DateTime.UtcNow,
                Source = "Binance"
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar preço: {ex.Message}");
            return null;
        }
    }
    
    public async Task<List<CryptoPrice>> GetMultiplePricesAsync(List<string> symbols)
    {
        var prices = new List<CryptoPrice>();
        
        foreach (var symbol in symbols)
        {
            var price = await GetPriceAsync(symbol);
            if (price != null)
            {
                prices.Add(price);
            }
        }
        
        return prices;
    }
}

public class BinanceTickerResponse
{
    public string symbol { get; set; } = string.Empty;
    public string price { get; set; } = string.Empty;
}