namespace Game_Bracket.Domain;

public abstract class TournamentUser
{
    public abstract string RoleName { get; }
    public abstract bool CanManageTournament { get; }
}

public sealed class Organizer : TournamentUser
{
    public override string RoleName => "Organizer";
    public override bool CanManageTournament => true;
}

public sealed class Spectator : TournamentUser
{
    public override string RoleName => "Spectator";
    public override bool CanManageTournament => false;
}
