namespace ConcursuriSportive;

public interface IComandaMeniu
{
    string Titlu { get; }

    bool EstePentru(Rol rol);

    void Executa();
}
