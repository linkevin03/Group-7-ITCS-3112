using System;
using Game_Bracket.Domain;
using Game_Bracket.Service;

namespace Game_Bracket.Contracts;

/// <summary>
/// Defines service operations for recording match results, advancing brackets, and finalizing tournaments.
/// </summary>
public interface ITournamentProgressionService
{
    /// <summary>
    /// Records the outcome of a match with the specified winner and loser.
    /// </summary>
    void RecordMatchResult(Match match, Team winner, Team loser);

    /// <summary>
    /// Advances the tournament bracket based on a completed match.
    /// </summary>
    void AdvanceBracket(Bracket bracket, Match completedMatch);

    /// <summary>
    /// Finalizes the tournament once all matches have a recorded winner and crowns the champion.
    /// </summary>
    TournamentCeremonyResult FinalizeTournament(Bracket bracket);
}
