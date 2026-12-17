namespace ConcursuriSportive;

public class Inscriere
{
    public Guid Id { get; private set; }
    public Guid ParticipantId { get; private set; }
    public string CodProba { get; private set; }
    public DateTime MomentSolicitare { get; private set; }
    public StatusInscriere Status { get; private set; }
    public RezultatMasurat? Rezultat { get; private set; }

    public bool EsteNeretrasa
    {
        get { return Status != StatusInscriere.Retrasa; }
    }

    public bool OcupaLoc
    {
        get { return Status == StatusInscriere.Confirmata || Status == StatusInscriere.InConcurs; }
    }

    public Inscriere(Guid participantId, string codProba, DateTime momentSolicitare)
    {
        Id = Guid.NewGuid();
        ParticipantId = participantId;
        CodProba = codProba;
        MomentSolicitare = momentSolicitare;
        Status = StatusInscriere.Solicitata;
    }

    internal void Confirma()
    {
        TreceIn(StatusInscriere.Confirmata);
    }

    internal void PornesteParticiparea()
    {
        TreceIn(StatusInscriere.InConcurs);
    }

    internal void Retrage()
    {
        TreceIn(StatusInscriere.Retrasa);
    }

    internal void Finalizeaza(RezultatMasurat rezultat)
    {
        TreceIn(StatusInscriere.Finalizata);
        Rezultat = rezultat;
    }

    private void TreceIn(StatusInscriere statusNou)
    {
        throw new NotImplementedException();
    }
}
