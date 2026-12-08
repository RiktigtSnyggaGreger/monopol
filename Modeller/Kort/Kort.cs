namespace Monopol.Modeller;

public abstract class Kort
{
    public string Text { get; }
    public bool MasteAnvanda { get; }

    protected Kort(string text, bool masteAnvanda = true)
    {
        Text = text;
        MasteAnvanda = masteAnvanda;
    }

    public abstract string Utfor(Spelare spelare);
}
