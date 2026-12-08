namespace Monopol.Modeller.Rutor;

public class Station : Egendom
{
    private const int BasHyra = 25;

    public Station(string namn, int pris) : base(namn, pris)
    {
    }

    public override int BeraknaHyra(int tarningsslag = 0)
    {
        var agare = HamtaAgare();
        if (agare == null)
            return 0;

        int antalStationer = agare.AntalEgendomarAvTyp<Station>();
        return BasHyra * (int)Math.Pow(2, Math.Max(0, antalStationer - 1));
    }
}
