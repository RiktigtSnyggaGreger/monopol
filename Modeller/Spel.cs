using Monopol.Modeller.Rutor;
namespace Monopol.Modeller;

public class Spel
{
    private readonly List<Spelare> _spelare;
    private Spelare _aktuell;
    private int _aktuellIndex;
    private readonly Spelbrade _brade;
    private readonly Bank _bank;
    private readonly Tarning[] _tarning;
    private readonly Kortlek _chans;
    private readonly Kortlek _allmanning;

    public Spel(
        List<Spelare> spelare,
        Spelbrade brade,
        Bank bank,
        Kortlek chans,
        Kortlek allmanning)
    {
        _spelare = spelare;
        _aktuellIndex = 0;
        _aktuell = _spelare[_aktuellIndex];
        _brade = brade;
        _bank = bank;
        _tarning = [new Tarning(), new Tarning()];
        _chans = chans;
        _allmanning = allmanning;
    }

    public Egendom? HamtaKopbarEgendom()
    {
        var ruta = _brade.HamtaRuta(_aktuell.Position());
        if (ruta is Egendom egendom && egendom.ArLedig())
        {
            return egendom;
        }
        return null;
    }

    public string KopAktuellEgendom()
    {
        var egendom = HamtaKopbarEgendom();
        if (egendom == null)
            return "Det finns ingen ledig egendom att köpa på den här rutan.";

        if (_aktuell.Kop(egendom))
            return $"{_aktuell.Namn} köpte {egendom.Namn} för {egendom.HamtaPris()} kr.";

        return $"{_aktuell.Namn} har inte råd att köpa {egendom.Namn} ({egendom.HamtaPris()} kr).";
    }

    public string AuktioneraAktuellEgendom(Dictionary<Spelare, int> bud)
    {
        var egendom = HamtaKopbarEgendom();
        if (egendom == null)
            return "Det finns ingen ledig egendom att auktionera ut på den här rutan.";

        return _bank.Auktion(egendom, bud);
    }

    public Spelare AktuellSpelare => _aktuell;

    public string SpelaTur()
    {
        if (_aktuell.IFangelse())
        {
            HanteraFangelse();
            return $"{_aktuell.Namn} är i fängelse.";
        }

        int slag1 = _tarning[0].Sla();
        int slag2 = _tarning[1].Sla();
        int slag = slag1 + slag2;

        bool passeradeGa = _aktuell.Flytta(slag);
        string text = $"{_aktuell.Namn} slog {slag1} + {slag2} = {slag}.";

        if (passeradeGa)
        {
            _bank.BetalaLon(_aktuell);
            text += " Passerade Gå och fick lön!";
        }

        var ruta = _brade.HamtaRuta(_aktuell.Position());
        string landningsText = ruta.LandaPa(_aktuell, slag);

        return $"{text} {landningsText}";
    }

    public void NastaSpelare()
    {
        for (int i = 0; i < _spelare.Count; i++)
        {
            _aktuellIndex = (_aktuellIndex + 1) % _spelare.Count;
            if (!_spelare[_aktuellIndex].ArBankrutt())
            {
                _aktuell = _spelare[_aktuellIndex];
                return;
            }
        }
    }

    public Kort DraKort(Spelare spelare, bool arChans)
    {
        Kortlek lek = arChans ? _chans : _allmanning;
        Kort kort = lek.DraKort();

        if (!kort.MasteAnvanda)
        {
            spelare.SparaKort(kort);
        }
        else
        {
            kort.Utfor(spelare);
            lek.LaggTillbaka(kort);
        }

        return kort;
    }

    public void HanteraFangelse()
    {
        // TODO: Implementera fängelseregler (slå lika, betala böter eller använd sparat kort)
    }
}
