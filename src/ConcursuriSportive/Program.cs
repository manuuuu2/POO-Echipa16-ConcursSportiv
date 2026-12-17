using ConcursuriSportive;

IUserInterface ui = new ConsoleUserInterface();
ReguliConcurs reguli = new ReguliConcurs();
Concurs concurs = new Concurs("Cupa Universității");

DateTime ziuaConcursului = DateTime.Now.Date.AddDays(30).AddHours(10);
concurs.AdaugaProba("A100", "100 m plat", TipProba.Timp,
    new MomentIncepere(ziuaConcursului), 8, reguli, DateTime.Now);
concurs.AdaugaProba("SL", "Săritură în lungime", TipProba.Distanta,
    new MomentIncepere(ziuaConcursului.AddHours(2)), 12, reguli, DateTime.Now);

List<IComandaMeniu> comenzi = new List<IComandaMeniu>();
comenzi.Add(new ListaProbeComanda(ui, concurs));
comenzi.Add(new AdaugaProbaComanda(ui, concurs, reguli));

AplicatieConsola aplicatie = new AplicatieConsola(ui, comenzi);
aplicatie.Ruleaza();
