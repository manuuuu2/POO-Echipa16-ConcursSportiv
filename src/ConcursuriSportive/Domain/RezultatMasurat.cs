namespace ConcursuriSportive;

public record RezultatMasurat
{
    public decimal Valoare { get; }
    public DateTime MomentInregistrare { get; }

    public RezultatMasurat(decimal valoare, DateTime momentInregistrare)
    {
        Valoare = valoare;
        MomentInregistrare = momentInregistrare;
    }
}
