namespace ConcursuriSportive;

public class ListaProbeComanda : IComandaMeniu
{
    private IUserInterface ui;
    private Concurs concurs;

    public ListaProbeComanda(IUserInterface ui, Concurs concurs)
    {
        this.ui = ui;
        this.concurs = concurs;
    }

    public string Titlu
    {
        get { return "Lista probelor"; }
    }

    public bool EstePentru(Rol rol)
    {
        return true;
    }

    public void Executa()
    {
        ui.Afiseaza("--- Probe ---");
        foreach (Proba proba in concurs.Probe)
            ui.Afiseaza(proba.ToString());
    }
}

public class AdaugaProbaComanda : IComandaMeniu
{
    private IUserInterface ui;
    private Concurs concurs;
    private ReguliConcurs reguli;

    public AdaugaProbaComanda(IUserInterface ui, Concurs concurs, ReguliConcurs reguli)
    {
        this.ui = ui;
        this.concurs = concurs;
        this.reguli = reguli;
    }

    public string Titlu
    {
        get { return "Adaugă o probă"; }
    }

    public bool EstePentru(Rol rol)
    {
        return rol == Rol.Organizator;
    }

    public void Executa()
    {
        string cod = ui.CitesteText("Cod probă");
        string nume = ui.CitesteText("Nume probă");

        ui.Afiseaza("Tip de clasament: 1. Timp  2. Distanță  3. Punctaj");
        int tipAles = ui.CitesteNumar("Alege tipul");
        TipProba tip;
        switch (tipAles)
        {
            case 1:
                tip = TipProba.Timp;
                break;
            case 2:
                tip = TipProba.Distanta;
                break;
            case 3:
                tip = TipProba.Punctaj;
                break;
            default:
                throw new ArgumentException("Tipul de clasament trebuie să fie 1, 2 sau 3.");
        }

        DateTime inceput = ui.CitesteData("Moment de început (zz.ll.aaaa hh:mm)");
        int capacitate = ui.CitesteNumar("Capacitate");

        Proba proba = concurs.AdaugaProba(cod, nume, tip, new MomentIncepere(inceput), capacitate, reguli, DateTime.Now);
        ui.Afiseaza($"Proba a fost adăugată: {proba}");
    }
}
