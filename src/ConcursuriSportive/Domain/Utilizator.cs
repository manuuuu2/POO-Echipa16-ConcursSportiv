namespace ConcursuriSportive;

public abstract class Utilizator
{
    public Guid Id { get; private set; }
    public string NumeUtilizator { get; private set; }
    public string NumeComplet { get; private set; }

    public string ParolaHash { get; private set; }

    public abstract Rol Rol { get; }

    public Utilizator(string numeUtilizator, string numeComplet, string parolaHash)
    {
        Id = Guid.NewGuid();
        NumeUtilizator = numeUtilizator;
        NumeComplet = numeComplet;
        ParolaHash = parolaHash;
    }
}
