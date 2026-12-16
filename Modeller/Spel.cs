using Monopol.Modeller.Rutor;
namespace Monopol.Modeller;

public class Spel
{
    private int _antalLikaIRad = 0;
    public bool FarSlaIgen { get; private set; }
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
        var aktiva = _spelare.Where(s => !s.ArBankrutt()).ToList();
        if (aktiva.Count == 1)
            return $"Spelet är över! Vinnaren är { aktiva[0].Namn }.";

        FarSlaIgen = false;

        if (_aktuell.ArBankrutt())
        {
            string namn = _aktuell.Namn;
            NastaSpelare();
            return $"{namn} är bankrutt och kan inte spela sin tur.";
        }


        if (_aktuell.IFangelse())
            return HanteraFangelse();

        int slag1 = _tarning[0].Sla();
        int slag2 = _tarning[1].Sla();
        int slag = slag1 + slag2;

        if (slag1 == slag2)
        {
            _antalLikaIRad++;
            if (_antalLikaIRad == 3)
            {
                _aktuell.GaTillFangelse();
                _antalLikaIRad = 0;
                return $"{_aktuell.Namn} slog lika ({slag1} + {slag2}) tre gånger i rad och hamnar i fängelse!";
            }
            FarSlaIgen = true;
        }
        else
        {
            _antalLikaIRad = 0;
        }

        bool passeradeGa = _aktuell.Flytta(slag);
        string text = $"{_aktuell.Namn} slog {slag1} + {slag2} = {slag}.";

        if (passeradeGa)
        {
            _bank.BetalaLon(_aktuell);
            text += " Passerade Gå och fick lön!";
        }

        var ruta = _brade.HamtaRuta(_aktuell.Position());
        string landningsText = ruta.LandaPa(_aktuell, slag);

        // Om spelaren precis hamnade i fängelse på rutan får den inte slå igen
        if (_aktuell.IFangelse() || _aktuell.ArBankrutt())
        {
            FarSlaIgen = false;
            _antalLikaIRad = 0;
        }

        return $"{text} {landningsText}";
    }

    public void NastaSpelare()
    {
        _antalLikaIRad = 0;
        FarSlaIgen = false;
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

    public string BetalaUrFangelse()
    {
        const int fangelseBoter = 1000;

        if (!_aktuell.IFangelse())
            return $"{_aktuell.Namn} är inte i fängelse.";

        if (_aktuell.Pengar() < fangelseBoter)
            return $"{_aktuell.Namn} inte råd med {fangelseBoter} kr och får slå tärningarna istället.";

        _aktuell.Betala(fangelseBoter);
        _aktuell.LamnaFangelse();
        return $"{_aktuell.Namn} betalade {fangelseBoter} kr och lämnade fängelset.";
    }

    public string HanteraFangelse()
    {
        int slag1 = _tarning[0].Sla();
        int slag2 = _tarning[1].Sla();
        int slag = slag1 + slag2;

        if (slag1 == slag2)
        {
            _aktuell.LamnaFangelse();
            bool passeradeGa = _aktuell.Flytta(slag);
            if (passeradeGa)
                _bank.BetalaLon(_aktuell);

            var ruta = _brade.HamtaRuta(_aktuell.Position());
            string landning = ruta.LandaPa(_aktuell, slag);
            return $"{_aktuell.Namn} slog lika ({slag1} + {slag2}) och slipper ut ur fängelset! {landning}";
        }

        _aktuell.OkaRundorIFangelse();

        if (_aktuell.RundorIFangelse() >= 3)
        {
            if (!_aktuell.Betala(1000))
                return $"{_aktuell.Namn} slog {slag1} + {slag2} (runda 3), hade inte råd med 50 kr i böter och gick i bankrutt!";

            _aktuell.LamnaFangelse();
            bool passeradeGa = _aktuell.Flytta(slag);
            if (passeradeGa)
                _bank.BetalaLon(_aktuell);

            var ruta = _brade.HamtaRuta(_aktuell.Position());
            string landning = ruta.LandaPa(_aktuell, slag);
            return $"{_aktuell.Namn} betalade 50 kr efter 3 rundor i fängelse och flyttade {slag} steg. {landning}";
        }

        return $"{_aktuell.Namn} slog {slag1} + {slag2} och blir kvar i fängelset (runda {_aktuell.RundorIFangelse()}/3).";
    }
}
