namespace Monopol.Modeller;

public class Ruta
{
    public string Namn { get; }

    public Ruta(string namn)
    {
        Namn = namn;
    }

    public virtual string LandaPa(Spelare spelare)
    {
        // Logiken för att hantera när en spelare landar på rutan kan implementeras här.
        return $"{spelare} landade på {Namn}.";
    }
}