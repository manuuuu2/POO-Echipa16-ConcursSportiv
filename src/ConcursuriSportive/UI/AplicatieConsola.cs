namespace ConcursuriSportive;

public class AplicatieConsola
{
    private IUserInterface ui;
    private List<IComandaMeniu> comenzi;

    public AplicatieConsola(IUserInterface ui, List<IComandaMeniu> comenzi)
    {
        this.ui = ui;
        this.comenzi = comenzi;
    }

    public void Ruleaza()
    {
        bool ruleaza = true;

        while (ruleaza)
        {
            ui.Afiseaza("\n=== Înscrieri la concursuri sportive ===");
            ui.Afiseaza("1. Organizator");
            ui.Afiseaza("2. Participant");
            ui.Afiseaza("0. Ieșire");

            int optiune = ui.CitesteNumar("Alege o opțiune");

            switch (optiune)
            {
                case 1:
                    MeniulRolului(Rol.Organizator);
                    break;
                case 2:
                    MeniulRolului(Rol.Participant);
                    break;
                case 0:
                    ruleaza = false;
                    break;
                default:
                    ui.Afiseaza("Opțiune invalidă.");
                    break;
            }
        }
    }

    private void MeniulRolului(Rol rol)
    {
        List<IComandaMeniu> comenziRol = new List<IComandaMeniu>();
        foreach (IComandaMeniu comanda in comenzi)
        {
            if (comanda.EstePentru(rol))
                comenziRol.Add(comanda);
        }

        while (true)
        {
            ui.Afiseaza($"\n--- Meniu {rol} ---");
            for (int i = 0; i < comenziRol.Count; i++)
                ui.Afiseaza($"{i + 1}. {comenziRol[i].Titlu}");
            ui.Afiseaza("0. Înapoi");

            int optiune = ui.CitesteNumar("Alege o opțiune");
            if (optiune == 0)
                return;

            if (optiune < 1 || optiune > comenziRol.Count)
            {
                ui.Afiseaza("Opțiune invalidă.");
                continue;
            }

            try
            {
                comenziRol[optiune - 1].Executa();
            }
            catch (ArgumentException ex)
            {
                ui.Afiseaza($"Eroare: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                ui.Afiseaza($"Eroare: {ex.Message}");
            }
            catch (NotImplementedException)
            {
                ui.Afiseaza("Funcționalitatea nu este implementată încă.");
            }
        }
    }
}
