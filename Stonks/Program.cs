using Moq;
using Stonks;

Mock<IStonkMarketService> stonkMarketMock = new();

// Configurer le mock
// En français : quand la méthode GetStonkValue(Stonk stonk) prend en paramètre Stonk.Aapl, elle retourne 42.42.
stonkMarketMock.Setup(x => x.GetStonkValue(Stonk.Aapl)).Returns(42.42M);
// En français : quand la méthode GetStonkValue(Stonk stonk) prend en paramètre Stonk.Opai, elle retourne 69.23.
stonkMarketMock.Setup(x => x.GetStonkValue(Stonk.Opai)).Returns(69.23M);

stonkMarketMock.SetupSequence(x => x.GetNbStonks(It.IsAny<Stonk>()))
    .Returns(3)
    .Returns(10);

StonksAnalyzerController analyzerController = new(stonkMarketMock.Object);

Console.WriteLine("Bienvenu dans votre portfolio. Voici vos actifs :");
Console.WriteLine("- Open AI  " + analyzerController.GetPortfolioStonkValue(Stonk.Opai));
Console.WriteLine("- Apple    " + analyzerController.GetPortfolioStonkValue(Stonk.Aapl));
Console.WriteLine("- NVIDIA   " + analyzerController.GetPortfolioStonkValue(Stonk.Nvda));
Console.WriteLine("- AMD      " + analyzerController.GetPortfolioStonkValue(Stonk.Amd));