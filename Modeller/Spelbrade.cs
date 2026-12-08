using Monopol.Modeller.Rutor;

namespace Monopol.Modeller;

public class Spelbrade
{
    private readonly Ruta[] _rutor;

    public Spelbrade()
    {
        _rutor = new Ruta[40];
    }

    public Spelbrade(Ruta[] rutor)
    {
        _rutor = rutor;
    }

    public int AntalRutor => _rutor.Length;

    public Ruta HamtaRuta(int position)
    {
        return _rutor[position % _rutor.Length];
    }
}
