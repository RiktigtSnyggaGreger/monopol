namespace Monopol.Modeller.Rutor;

public class Verk : Egendom
{
    public Verk(string namn, int pris) : base(namn, pris)
    {
    }

    public override int BeraknaHyra(int tarningsslag = 0)
    {
        var agare = HamtaAgare();
        if (agare == null)
            return 0;

        int antalVerk = agare.AntalEgendomarAvTyp<Verk>();
        int multiplikator = antalVerk >= 2 ? 10 : 4;
        return tarningsslag * multiplikator;
    }
}
