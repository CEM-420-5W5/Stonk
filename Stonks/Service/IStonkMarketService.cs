namespace Stonks;

public enum Stonk
{
    Nvda, // NVIDIA
    Opai, // Open AI
    Aapl, // Apple
    Amd, // AMD
}

public interface IStonkMarketService
{
    decimal GetStonkValue(Stonk stonk);

    int GetNbStonks(Stonk stonk);
}