using Microsoft.AspNetCore.Mvc;
using CryptoTreasury.API.Models;
using CryptoTreasury.API.Services;

namespace CryptoTreasury.API.Controllers;

[ApiController]
[Route("CryptoPrices")]
public class CryptoPricesController : ControllerBase
{
    private readonly IBinanceService _binanceService;
    private readonly IFileStorageService _storageService;

    public CryptoPricesController(
        IBinanceService binanceService,
        IFileStorageService storageService)
    {
        _binanceService = binanceService;
        _storageService = storageService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CryptoPrice>>> GetPrices()
    {
        var symbols = new List<string> { "BTC", "ETH", "BNB" };
        var prices = await _binanceService.GetMultiplePricesAsync(symbols);

        return Ok(prices);
    }

    [HttpGet("{symbol}")]
    public async Task<ActionResult<CryptoPrice>> GetPrice(string symbol)
    {
        var price = await _binanceService.GetPriceAsync(symbol);

        if (price == null)
        {
            return NotFound(new { message = $"Símbolo {symbol} não encontrado" });
        }

        return Ok(price);
    }


    [HttpPost("collect")]
    public async Task<ActionResult> CollectAndSave()
    {
        var symbols = new List<string> { "BTC", "ETH", "BNB", "ADA", "SOL" };
        var prices = await _binanceService.GetMultiplePricesAsync(symbols);

        await _storageService.SavePricesAsync(prices);

        return Ok(new
        {
            message = "Preços coletados e salvos com sucesso!",
            count = prices.Count,
            timestamp = DateTime.Now
        });
    }
}