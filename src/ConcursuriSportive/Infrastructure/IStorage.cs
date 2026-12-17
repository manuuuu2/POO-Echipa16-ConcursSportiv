namespace ConcursuriSportive;

public interface IStorage
{
    Concurs? Incarca();

    void Salveaza(Concurs concurs);
}
