namespace ConcursuriSportive;

public class JsonStorage : IStorage
{
    private string caleFisier;

    public JsonStorage(string caleFisier)
    {
        this.caleFisier = caleFisier;
    }

    public Concurs? Incarca()
    {
        throw new NotImplementedException();
    }

    public void Salveaza(Concurs concurs)
    {
        throw new NotImplementedException();
    }
}
