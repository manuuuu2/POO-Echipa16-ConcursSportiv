namespace ConcursuriSportive;

public class RegulaTimp : RegulaClasament
{
    public override TipProba Tip
    {
        get { return TipProba.Timp; }
    }

    public override string Unitate
    {
        get { return "secunde"; }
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
