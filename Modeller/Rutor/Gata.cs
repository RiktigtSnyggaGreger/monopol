namespace Monopol.Modeller.Rutor;

public class Gata : Egendom
{
    private int _antalHus;
    private readonly string _farg;
    private readonly int _hyra;

    public Gata(string namn, int pris, string farg, int hyra) : base(namn, pris)
    {
        _farg = farg;
        _hyra = hyra;
        _antalHus = 0;
    }

    public string Farg()
    {
        return _farg;
    }
    public int AntalHus()
    {
        return _antalHus;
    }

    public override int BeraknaHyra(int tarningsslag = 0)
    {
        if (ArLedig())
            return 0;

        return _hyra * (_antalHus + 1);
    }
}
