namespace ConcursuriSportive;

public partial class Concurs
{
    private List<Proba> _probe = new List<Proba>();
    private List<Inscriere> _inscrieri = new List<Inscriere>();

    public Guid Id { get; private set; }
    public string Nume { get; private set; }

    public IReadOnlyCollection<Proba> Probe
    {
        get { return _probe.AsReadOnly(); }
    }

    public IReadOnlyCollection<Inscriere> Inscrieri
    {
        get { return _inscrieri.AsReadOnly(); }
    }

    public Concurs(string nume)
    {
        Id = Guid.NewGuid();
        Nume = nume;
    }

    public Proba AdaugaProba(string cod, string nume, TipProba tip, MomentIncepere inceput,
        int capacitate, ReguliConcurs reguli, DateTime acum)
    {
        foreach (Proba existenta in _probe)
        {
            if (existenta.Cod.Equals(cod.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Există deja o probă cu codul {cod}.");
        }

        if (!inceput.EsteInViitor(acum))
            throw new ArgumentException("Momentul de început trebuie să fie în viitor.");

        if (capacitate < reguli.CapacitateMinima || capacitate > reguli.CapacitateMaxima)
            throw new ArgumentException(
                $"Capacitatea trebuie să fie între {reguli.CapacitateMinima} și {reguli.CapacitateMaxima}.");

        Proba proba = new Proba(cod, nume, tip, inceput, capacitate);
        _probe.Add(proba);
        return proba;
    }

    public void SchimbaCapacitatea(string codProba, int capacitateNoua, ReguliConcurs reguli)
    {
        throw new NotImplementedException();
    }
}
