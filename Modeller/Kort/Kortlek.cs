namespace Monopol.Modeller;

public class Kortlek
{
    private readonly List<Kort> _kort;

    public Kortlek(List<Kort> kort)
    {
        _kort = new List<Kort>(kort);
    }

    public void Blanda()
    {
        for (int i = _kort.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (_kort[i], _kort[j]) = (_kort[j], _kort[i]);
        }
    }

    public Kort DraKort()
    {
        Kort kort = _kort[0];
        _kort.RemoveAt(0);
        return kort;
    }

    public void LaggTillbaka(Kort kort)
    {
        _kort.Add(kort);
    }
}
