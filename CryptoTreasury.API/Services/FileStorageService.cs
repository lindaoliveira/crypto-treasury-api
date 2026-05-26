using System.Text.Json;
using CryptoTreasury.API.Models;

namespace CryptoTreasury.API.Services;

public interface IFileStorageService
{
    Task SavePricesAsync(List<CryptoPrice> prices);
    Task<List<CryptoPrice>> LoadPricesAsync(DateTime date);
}

public class FileStorageService : IFileStorageService
{
    private const string DATA_FOLDER = "data";
    
    public FileStorageService()
    {
        if (!Directory.Exists(DATA_FOLDER))
        {
            Directory.CreateDirectory(DATA_FOLDER);
        }
    }
    
    public async Task SavePricesAsync(List<CryptoPrice> prices)
    {
        var fileName = $"prices_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
        var filePath = Path.Combine(DATA_FOLDER, fileName);
        
        var json = JsonSerializer.Serialize(prices, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        
        // Salva no arquivo
        await File.WriteAllTextAsync(filePath, json);
        
        Console.WriteLine($"Preços salvos em: {filePath}");
    }

    public async Task<List<CryptoPrice>> LoadPricesAsync(DateTime date)
    {
        var pattern = $"prices_{date:yyyy-MM-dd}*.json";
        var files = Directory.GetFiles(DATA_FOLDER, pattern);
        
        if (files.Length == 0)
        {
            return new List<CryptoPrice>();
        }

        var latestFile = files.OrderByDescending(f => f).First();
        var json = await File.ReadAllTextAsync(latestFile);
        
        var prices = JsonSerializer.Deserialize<List<CryptoPrice>>(json);
        return prices ?? new List<CryptoPrice>();
    }
}