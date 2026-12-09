using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public class Skattruta : Ruta
{
    private readonly int _belopp;

    public Skattruta(string namn, int belopp) : base(namn)
    {
        _belopp = belopp;
    }

    public override string LandaPa(Spelare spelare, int tarningsslag = 0)
    {
        spelare.Betala(_belopp);
        return $"{spelare.Namn} landade på {Namn} och betalade {_belopp} kr i skatt.";
    }
}
