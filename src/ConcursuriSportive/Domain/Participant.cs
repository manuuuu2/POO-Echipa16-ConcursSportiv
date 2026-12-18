namespace ConcursuriSportive;

public class Participant : Utilizator
{
    public DataNasterii DataNasterii { get; private set; }

    public override Rol Rol
    {
        get { return Rol.Participant; }
    }

    public Participant(string numeUtilizator, string numeComplet, string parolaHash, DataNasterii dataNasterii)
        : base(numeUtilizator, numeComplet, parolaHash)
    {
        DataNasterii = dataNasterii;
    }
}
