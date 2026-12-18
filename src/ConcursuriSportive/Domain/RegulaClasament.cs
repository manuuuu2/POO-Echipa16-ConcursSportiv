namespace ConcursuriSportive;

public abstract class RegulaClasament
{
    public abstract TipProba Tip { get; }
    public abstract string Unitate { get; }

    public abstract void Valideaza(decimal valoare);

    public abstract int Compara(RezultatMasurat a, RezultatMasurat b);

    public static RegulaClasament Pentru(TipProba tip)
    {
        switch (tip)
        {
            case TipProba.Timp:
                return new RegulaTimp();
            case TipProba.Distanta:
                return new RegulaDistanta();
            default:
                return new RegulaPunctaj();
        }
    }
}
