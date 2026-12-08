using Monopol.Modeller.Rutor;

namespace Monopol.Modeller;

public class Bank
{
    private readonly int _lonVidGa;

    public Bank(int lonVidGa = 200)
    {
        _lonVidGa = lonVidGa;
    }

    public void BetalaLon(Spelare spelare)
    {
        spelare.TaEmot(_lonVidGa);
    }

    public void Auktion(Egendom egendom, List<Spelare> spelare)
    {
        // TODO: Implementera auktionslogik när spelare väljer att inte köpa en egendom
    }
}
