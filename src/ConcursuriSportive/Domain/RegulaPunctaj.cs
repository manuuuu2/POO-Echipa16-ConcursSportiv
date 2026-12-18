namespace ConcursuriSportive;

public class RegulaPunctaj : RegulaClasament
{
    public override TipProba Tip
    {
        get { return TipProba.Punctaj; }
    }

    public override string Unitate
    {
        get { return "puncte"; }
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
