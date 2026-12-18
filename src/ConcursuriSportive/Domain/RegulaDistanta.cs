namespace ConcursuriSportive;

public class RegulaDistanta : RegulaClasament
{
    public override TipProba Tip
    {
        get { return TipProba.Distanta; }
    }

    public override string Unitate
    {
        get { return "metri"; }
    }

    public override void Valideaza(decimal valoare)
    {
        throw new NotImplementedException();
    }

    public override int Compara(RezultatMasurat a, RezultatMasurat b)
    {
        throw new NotImplementedException();
    }
}
