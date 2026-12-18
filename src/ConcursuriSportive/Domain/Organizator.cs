namespace ConcursuriSportive;

public class Organizator : Utilizator
{
    public override Rol Rol
    {
        get { return Rol.Organizator; }
    }

    public Organizator(string numeUtilizator, string numeComplet, string parolaHash)
        : base(numeUtilizator, numeComplet, parolaHash)
    {
    }
}
