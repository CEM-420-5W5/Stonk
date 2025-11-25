namespace Stonks;

public class StonksAnalyzerController(IStonkMarketService stonkMarketService)
{
    public decimal GetPortfolioStonkValue(Stonk stonk)
    {
        return stonkMarketService.GetNbStonks(stonk) * stonkMarketService.GetStonkValue(stonk);
    }
}