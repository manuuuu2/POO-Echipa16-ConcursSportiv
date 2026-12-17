namespace ConcursuriSportive;

public record DataNasterii
{
    public DateOnly Valoare { get; }

    public DataNasterii(DateOnly valoare)
    {
        Valoare = valoare;
    }

    public int VarstaLa(DateOnly data)
    {
        throw new NotImplementedException();
    }
}
