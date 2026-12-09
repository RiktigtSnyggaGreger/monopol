using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public abstract class Egendom : Ruta
{
    private readonly int _pris;
    private Spelare? _agare;

    protected Egendom(string namn, int pris) : base(namn)
    {
        _pris = pris;
    }

    public int HamtaPris()
    {
        return _pris;
    }

    public Spelare? HamtaAgare()
    {
        return _agare;
    }

    internal void SattAgare(Spelare? spelare)
    {
        _agare = spelare;
    }

    public bool ArLedig()
    {
        return _agare == null;
    }

    public abstract int BeraknaHyra(int tarningsslag = 0);

    public override string LandaPa(Spelare spelare, int tarningsslag = 0)
    {
        if (ArLedig())
            return $"{spelare.Namn} landade på {Namn}, som är till salu för {_pris} kr.";

        if (_agare == spelare)
            return $"{spelare.Namn} landade på sin egen egendom {Namn}.";

        int hyra = BeraknaHyra(tarningsslag);

        if (spelare.Betala(hyra))
        {
            _agare!.TaEmot(hyra);
            return $"{spelare.Namn} landade på {Namn} och betalade {hyra} kr i hyra till {_agare.Namn}.";
        }

        return $"{spelare.Namn} hade inte råd med {hyra} kr i hyra på {Namn} och gick i bankrutt!";
    }
}
