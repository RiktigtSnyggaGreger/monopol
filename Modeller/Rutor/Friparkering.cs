using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public class Friparkering : Ruta
{
    public Friparkering(string namn) : base(namn)
    {
    }

    public override string LandaPa(Spelare spelare, int tarningsslag = 0)
    {
        return $"{spelare.Namn} landade på {Namn}.";
    }
}
