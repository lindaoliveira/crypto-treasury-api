# Crypto Treasury API

Projeto desenvolvido em ASP.NET Core para consulta de preços de criptomoedas utilizando a API pública da Binance.

## Tecnologias

- .NET 8
- ASP.NET Core
- xUnit
- FluentAssertions

## Funcionalidades

- Consulta de preços de criptomoedas
- Integração com API da Binance
- Salvamento local dos dados em JSON
- Testes unitários

## Como executar

```bash
git clone https://github.com/lindaoliveira/crypto-treasury-api.git
cd crypto-treasury-api
dotnet run --project CryptoTreasury.API
```

## Executar testes

```bash
dotnet test
```

## Endpoint

```http
GET /api/cryptoprices
```
