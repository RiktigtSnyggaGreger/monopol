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

    public Spelare AktuellSpelare => _aktuell;

    public void SpelaTur()
    {
        if (_aktuell.IFangelse())
        {
            HanteraFangelse();
            return;
        }

        int slag = _tarning[0].Sla() + _tarning[1].Sla();
        bool passeradeGa = _aktuell.Flytta(slag);

        if (passeradeGa)
            _bank.BetalaLon(_aktuell);

        var ruta = _brade.HamtaRuta(_aktuell.Position());
        ruta.LandaPa(_aktuell);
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
