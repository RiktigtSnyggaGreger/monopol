using Monopol.Modeller.Rutor;

namespace Monopol.Modeller;

public class Bank
{
    private readonly int _lonVidGa;

    public Bank(int lonVidGa = 4000)
    {
        _lonVidGa = lonVidGa;
    }

    public void BetalaLon(Spelare spelare)
    {
        spelare.TaEmot(_lonVidGa);
    }

    public string Auktion(Egendom egendom, Dictionary<Spelare, int> bud)
    {
        if (!egendom.ArLedig())
            return $"{egendom.Namn} är inte till salu.";
        
        Spelare? vinnare = null;
        int hogstaBud = 0;

        foreach (var (spelare, belopp) in bud) 
        {
            if (spelare.ArBankrutt() || belopp <= 0)
                continue;
            if (belopp > hogstaBud && spelare.Pengar() >= belopp)
            {
                hogstaBud = belopp;
                vinnare = spelare;
            }
        }

        if (vinnare == null)
            return $"{egendom.Namn} blev inte såld.";

        vinnare.Kop(egendom, hogstaBud);
        return $"{vinnare.Namn} köpte {egendom.Namn} för {hogstaBud} kronor.";
    }
}
