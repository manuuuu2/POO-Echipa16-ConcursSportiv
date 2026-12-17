namespace ConcursuriSportive;

public class Proba
{
    public string Cod { get; private set; }
    public string Nume { get; private set; }
    public TipProba Tip { get; private set; }
    public MomentIncepere Inceput { get; private set; }
    public int Capacitate { get; private set; }

    public RegulaClasament Regula
    {
        get { return RegulaClasament.Pentru(Tip); }
    }

    public Proba(string cod, string nume, TipProba tip, MomentIncepere inceput, int capacitate)
    {
        if (string.IsNullOrWhiteSpace(cod))
            throw new ArgumentException("Codul probei este obligatoriu.");
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele probei este obligatoriu.");

        Cod = cod.Trim().ToUpper();
        Nume = nume.Trim();
        Tip = tip;
        Inceput = inceput;
        Capacitate = capacitate;
    }

    internal void SchimbaCapacitatea(int capacitateNoua, int locuriOcupate, ReguliConcurs reguli)
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        return $"{Cod} — {Nume} ({Tip}, start {Inceput}, capacitate {Capacitate})";
    }
}
