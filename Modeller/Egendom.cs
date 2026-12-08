namespace Monopol.Modeller;

public class Egendom: Ruta
{
    private int _pris;
    private Spelare? _agare;

    public Egendom(string namn, int pris) : base(namn)
    {
        _pris = pris;
    }

    public int HamtaPris()
    {
        return _pris;
    }

    public Spelare? HämtaAgare()
    {
        return _agare;
    }

    public void SattAgare(Spelare? spelare)
    {
        _agare = spelare;
    }
    public bool ArLedig()
    {
        return _agare == null;
    }

    public int BeraknaHyra()
    {
        if (_agare == null)
            return 0;

        return _pris / 10;
    }

    public override string LandaPa(Spelare spelare)
    {
        if (ArLedig())
            return $"{spelare.Namn} landade på {Namn}, som är till salu för {_pris} kr.";

        if (_agare == spelare)
            return $"{spelare.Namn} landade på sin egen egendom {Namn}.";

        return $"{spelare.Namn} landade på {Namn} och ska betala {BeraknaHyra()} kr i hyra.";
    }

}