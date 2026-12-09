using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public abstract class Ruta
{
    public string Namn { get; }

    public Ruta(string namn)
    {
        Namn = namn;
    }

    public abstract string LandaPa(Spelare spelare, int tarningsslag = 0);
}