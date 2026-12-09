namespace Monopol.Modeller;

public class Tarning
{
    private int _varde;

    public int Varde() 
    {
        return _varde;
    }

    public int Sla()
    {
        _varde = Random.Shared.Next(1, 7);
        return _varde;
    }
}
