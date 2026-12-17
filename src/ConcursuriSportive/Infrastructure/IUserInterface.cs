namespace ConcursuriSportive;

public interface IUserInterface
{
    void Afiseaza(string text);
    string CitesteText(string eticheta);
    int CitesteNumar(string eticheta);
    DateTime CitesteData(string eticheta);
}
