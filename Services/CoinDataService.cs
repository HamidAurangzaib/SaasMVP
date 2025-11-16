using SaasMVP.Shared;

namespace SaasMVP.Services;

public interface ICoinDataService
{
    ChartData GetCoinPriceChartData(string coinSymbol, int days = 30);
    ChartData GetMarketCapChartData(int days = 30);
    List<CoinPrice> GetCoinPrices();
}

public class CoinDataService : ICoinDataService
{
    private readonly Random _random = new Random(42); // Fixed seed for consistent data

    public ChartData GetCoinPriceChartData(string coinSymbol, int days = 30)
    {
        var labels = new List<string>();
        var prices = new List<double>();
        
        var basePrice = GetBasePrice(coinSymbol);
        var currentPrice = basePrice;
        var startDate = DateTime.Now.AddDays(-days);

        // Ensure we have at least 10 data points for better visualization
        var dataPoints = Math.Max(days, 10);

        for (int i = 0; i < dataPoints; i++)
        {
            var date = startDate.AddDays(i * days / (double)dataPoints);
            
            // Format label based on days
            if (days <= 1)
                labels.Add(date.ToString("HH:mm"));
            else if (days <= 7)
                labels.Add(date.ToString("ddd"));
            else if (days <= 30)
                labels.Add(date.ToString("MMM dd"));
            else if (days <= 365)
                labels.Add(date.ToString("MMM"));
            else
                labels.Add(date.ToString("MMM yyyy"));

            // Simulate price movement with some volatility
            var volatility = coinSymbol.ToUpper() switch
            {
                "BTC" => 0.03,
                "ETH" => 0.035,
                "SPX" => 0.015,
                "NDX" => 0.02,
                _ => 0.025
            };
            
            var change = (_random.NextDouble() - 0.5) * volatility;
            currentPrice = currentPrice * (1 + change);
            prices.Add(Math.Round(currentPrice, 2));
        }

        var isPositive = prices.Last() > prices.First();
        var color = isPositive ? "rgb(16, 185, 129)" : "rgb(239, 68, 68)"; // green or red

        Console.WriteLine($"Generated chart data for {coinSymbol}: {labels.Count} labels, {prices.Count} prices");

        return new ChartData
        {
            Labels = labels,
            Datasets = new List<ChartDataset>
            {
                new ChartDataset
                {
                    Label = coinSymbol,
                    Data = prices,
                    BorderColor = color,
                    BackgroundColor = color,
                    Fill = true,
                    BorderWidth = 2.5,
                    Tension = 0.4,
                    PointRadius = 0,
                    PointBackgroundColor = color,
                    PointBorderColor = "#ffffff"
                }
            }
        };
    }

    public ChartData GetMarketCapChartData(int days = 30)
    {
        var labels = new List<string>();
        var marketCaps = new List<double>();
        
        var baseMarketCap = 3.27; // 3.27T USD
        var currentMarketCap = baseMarketCap;
        var startDate = DateTime.Now.AddDays(-days);

        for (int i = 0; i < days; i++)
        {
            var date = startDate.AddDays(i);
            
            if (days <= 7)
                labels.Add(date.ToString("ddd"));
            else if (days <= 30)
                labels.Add(date.ToString("MMM dd"));
            else
                labels.Add(date.ToString("MMM yyyy"));

            var change = (_random.NextDouble() - 0.5) * 0.03;
            currentMarketCap = currentMarketCap * (1 + change);
            marketCaps.Add(Math.Round(currentMarketCap, 2));
        }

        return new ChartData
        {
            Labels = labels,
            Datasets = new List<ChartDataset>
            {
                new ChartDataset
                {
                    Label = "Market Cap (T USD)",
                    Data = marketCaps,
                    BorderColor = "#3b82f6",
                    BackgroundColor = "#3b82f620",
                    Fill = true,
                    BorderWidth = 2,
                    Tension = 0.4,
                    PointRadius = 0
                }
            }
        };
    }

    public List<CoinPrice> GetCoinPrices()
    {
        return new List<CoinPrice>
        {
            // Major Indices
            new CoinPrice("SPX", "S&P 500", 5773.22, 1.15, true),
            new CoinPrice("NDX", "Nasdaq 100", 25479.28, -1.90, false),
            new CoinPrice("DJI", "Dow Jones", 42141.54, 0.85, true),
            new CoinPrice("NI225", "Nikkei 225", 51497.20, -1.74, false),
            new CoinPrice("000001", "SSE Composite", 3960.18, -0.41, false),
            new CoinPrice("UKX", "FTSE 100", 9714.96, 0.14, true),
            new CoinPrice("DAX", "DAX", 23949.11, -0.76, false),
            new CoinPrice("PX1", "CAC 40", 8067.53, -0.52, false),
            
            // Cryptocurrencies
            new CoinPrice("BTC", "Bitcoin", 67500.00, 2.5, true),
            new CoinPrice("ETH", "Ethereum", 3450.00, 1.8, true),
            new CoinPrice("BNB", "Binance Coin", 620.00, -0.5, false),
            new CoinPrice("SOL", "Solana", 185.00, 4.2, true),
            new CoinPrice("ADA", "Cardano", 0.65, 1.2, true),
            new CoinPrice("XRP", "Ripple", 0.58, -1.1, false),
            new CoinPrice("DOT", "Polkadot", 7.20, 2.8, true),
            new CoinPrice("DOGE", "Dogecoin", 0.15, 3.5, true),
            new CoinPrice("MATIC", "Polygon", 0.95, 1.5, true),
            new CoinPrice("AVAX", "Avalanche", 38.50, 2.1, true)
        };
    }

    private double GetBasePrice(string symbol)
    {
        return symbol.ToUpper() switch
        {
            // Cryptocurrencies
            "BTC" => 67500.00,
            "ETH" => 3450.00,
            "BNB" => 620.00,
            "SOL" => 185.00,
            "ADA" => 0.65,
            "XRP" => 0.58,
            "DOT" => 7.20,
            "DOGE" => 0.15,
            "MATIC" => 0.95,
            "AVAX" => 38.50,
            
            // Major Indices
            "SPX" => 5773.22,
            "NDX" => 25474.41,
            "DJI" => 42141.54,
            "NI225" => 51497.20,
            "000001" => 3960.18,
            "UKX" => 9714.96,
            "DAX" => 23949.11,
            "PX1" => 8067.53,
            
            // Market Indicators
            "TOTAL" => 3270000000000.0, // Crypto market cap in USD
            "DXY" => 100.227, // US Dollar Index
            "US10Y" => 4.085, // US 10-year yield
            
            _ => 1000.00
        };
    }
}

public class CoinPrice
{
    public string Symbol { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public double ChangePercent { get; set; }
    public bool IsPositive { get; set; }

    public CoinPrice(string symbol, string name, double price, double changePercent, bool isPositive)
    {
        Symbol = symbol;
        Name = name;
        Price = price;
        ChangePercent = changePercent;
        IsPositive = isPositive;
    }
}



