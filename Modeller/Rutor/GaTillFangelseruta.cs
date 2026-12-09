using Monopol.Modeller;

namespace Monopol.Modeller.Rutor;

public class GaTillFangelseRuta : Ruta
    {
        public GaTillFangelseRuta(string namn = "Gå till fängelse") : base(namn)
        {
        }

        public override string LandaPa(Spelare spelare, int tarningsslag = 0)
        {
            spelare.GaTillFangelse();
            return $"{spelare.Namn} landade på {Namn} och hamnar direkt i fängelse!";
        }
    }