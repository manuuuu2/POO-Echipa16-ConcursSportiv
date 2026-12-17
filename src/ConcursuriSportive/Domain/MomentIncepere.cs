namespace ConcursuriSportive;

public record MomentIncepere
{
    public DateTime Valoare { get; }

    public MomentIncepere(DateTime valoare)
    {
        Valoare = valoare;
    }

    public bool EsteInViitor(DateTime acum)
    {
        return Valoare > acum;
    }

    public bool AInceput(DateTime acum)
    {
        return acum >= Valoare;
    }

    public override string ToString()
    {
        return Valoare.ToString("dd.MM.yyyy HH:mm");
    }
}
