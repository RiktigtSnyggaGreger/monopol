using Monopol.Modeller.Rutor;

namespace Monopol.Modeller;

public class Spelare
{
    public string Namn { get; }
    private int _pengar = 1500;
    private int _position = 0;
    private bool _iFangelse = false;
    private int _rundorIFangelse = 0;
    private bool _arBankrutt = false;
    private readonly List<Egendom> _egendomar = new();
    private readonly List<Kort> _sparadeKort = new();

    public Spelare(string namn)
    {
        Namn = namn;
    }

    public int Pengar()
    {
        return _pengar;
    }

    public int Position()
    {
        return _position;
    }

    public bool IFangelse()
    {
        return _iFangelse;
    }

    public int RundorIFangelse()
    {
        return _rundorIFangelse;
    }

    public bool ArBankrutt()
    {
        return _arBankrutt;
    }

    public int AntalEgendomarAvTyp<T>() where T : Egendom
    {
        return _egendomar.OfType<T>().Count();
    }

    public void SparaKort(Kort kort)
    {
        _sparadeKort.Add(kort);
    }

    public IReadOnlyList<Kort> SparadeKort()
    {
        return _sparadeKort.AsReadOnly();
    }

    public void TaEmot(int belopp)
    {
        if (belopp < 0)
            throw new ArgumentException("Beloppet kan inte vara negativt.", nameof(belopp));
        _pengar += belopp;
    }

    public bool Betala(int belopp)
    {
        if (belopp < 0)
            throw new ArgumentException("Beloppet kan inte vara negativt.", nameof(belopp));

        if (!HarRad(belopp))
        {
            HanteraBankrutt();
            return false;
        }

        _pengar -= belopp;
        return true;
    }

    public bool Kop(Egendom egendom, int? pris = null)
    {
        if (_arBankrutt)
            return false;

        int kostnad = pris ?? egendom.HamtaPris();

        if (!egendom.ArLedig() || kostnad < 0 || !HarRad(kostnad))
            return false;

        Betala(kostnad);
        _egendomar.Add(egendom);
        egendom.SattAgare(this);
        return true;
    }

    public void GaTillFangelse()
    {
        _iFangelse = true;
        _position = 10;
        _rundorIFangelse = 0;
    }
    public void LamnaFangelse()
    {
        _iFangelse = false;
        _rundorIFangelse = 0;
    }

    // Går Detta och göra till INTE en funktion?
    public void OkaRundorIFangelse()
    {
        _rundorIFangelse++;
    }

    public bool Flytta(int steg)
    {
        // Kan INTE flytta baklänges eller till en negativ position. Om spelaren passerar start får den 200 kr.
        if (_position < 0 || steg < 0)
            return false;
        

        _position += steg;

        if (_position >= 40)
        {
            _position -= 40;
            return true;
        }

        return false;
    }

    private bool KanSalja(Egendom egendom)
    {
        return _egendomar.Contains(egendom);
    }

    public bool Salj(Egendom egendom)
    {
        if (!KanSalja(egendom))
            return false;

        _egendomar.Remove(egendom);
        egendom.SattAgare(null);
        _pengar += egendom.HamtaPris() / 2;
        return true;
    }

    private bool HarRad(int belopp)
    {
        return _pengar >= belopp;
    }

    private void HanteraBankrutt()
    {
        _pengar = 0;
        _arBankrutt = true;
        foreach (var e in _egendomar)
        {
            e.SattAgare(null);
        }
        _egendomar.Clear();
    }
}
