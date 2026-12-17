namespace ConcursuriSportive;

public class ReguliConcurs
{
    public int CapacitateMinima { get; private set; } = 5;
    public int CapacitateMaxima { get; private set; } = 100;
    public int MaxInscrieriPerParticipant { get; private set; } = 3;
    public int MaxInscrieriPerProba { get; private set; } = 1;
    public int VarstaMinima { get; private set; } = 16;
    public int OreMinimeInainteDeRetragere { get; private set; } = 2;
    public int OreInchidereSolicitari { get; private set; } = 24;
    public int MaxProbeDeTimpPerParticipant { get; private set; } = 2;
}
