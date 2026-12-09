using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public class Kortruta : Ruta
{
    private readonly Kortlek _kortlek;
    private readonly bool _arChans;

    public Kortruta(string namn, Kortlek kortlek, bool arChans) : base(namn)
    {
        _kortlek = kortlek;
        _arChans = arChans;
    }

    public bool ArChans => _arChans;

    public override string LandaPa(Spelare spelare, int tarningsslag = 0)
    {
        Kort kort = _kortlek.DraKort();

        if (!kort.MasteAnvanda)
        {
            spelare.SparaKort(kort);
            return $"{spelare.Namn} sparade kortet: {kort.Text}";
        }

        string resultat = kort.Utfor(spelare);
        _kortlek.LaggTillbaka(kort);
        return resultat;
    }
}
