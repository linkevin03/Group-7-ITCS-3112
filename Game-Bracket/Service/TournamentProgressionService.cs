using System;
using System.Collections.Generic;
using System.Linq;
using Game_Bracket.Contracts;
using Game_Bracket.Domain;

namespace Game_Bracket.Service;

public sealed class TournamentCeremonyResult
{
    public string Status { get; }
    public Team Champion { get; }
    public int TotalMatches { get; }

    public TournamentCeremonyResult(string status, Team champion, int totalMatches)
    {
        Status = status;
        Champion = champion;
        TotalMatches = totalMatches;
    }
}

public class TournamentProgressionService : ITournamentProgressionService
{
    public void RecordMatchResult(Match match, Team winner, Team loser)
    {
        if (match == null)
        {
            throw new ArgumentNullException(nameof(match));
        }

        if (winner == null)
        {
            throw new ArgumentNullException(nameof(winner));
        }

        if (loser == null)
        {
            throw new ArgumentNullException(nameof(loser));
        }

        if (ReferenceEquals(winner, loser))
        {
            throw new ArgumentException("Winner and loser cannot be the same team.");
        }

        if (!ReferenceEquals(winner, match.Team1) && !ReferenceEquals(winner, match.Team2))
        {
            throw new ArgumentException("Winner must be one of the competing teams.");
        }

        if (!ReferenceEquals(loser, match.Team1) && !ReferenceEquals(loser, match.Team2))
        {
            throw new ArgumentException("Loser must be one of the competing teams.");
        }

        match.SetWinner(winner);
        winner.RecordWin();
        loser.RecordLoss();

        // Trigger team elimination for the loser
        if (!loser.IsEliminated)
        {
            loser.Eliminate();
        }
    }

    public void AdvanceBracket(Bracket bracket, Match completedMatch)
    {
        if (bracket == null)
        {
            throw new ArgumentNullException(nameof(bracket));
        }

        if (completedMatch == null)
        {
            throw new ArgumentNullException(nameof(completedMatch));
        }

        if (completedMatch.Winner == null)
        {
            throw new InvalidOperationException("Cannot advance bracket using an uncompleted match.");
        }

        // Generate the next round matches using the bracket type strategy
        var nextRoundNumber = completedMatch.RoundNumber + 1;
        var nextRoundMatches = bracket.Type.GenerateNextRound(bracket.Matches, nextRoundNumber);
    }

    public TournamentCeremonyResult FinalizeTournament(Bracket bracket)
    {
        if (bracket == null)
        {
            throw new ArgumentNullException(nameof(bracket));
        }

        if (bracket.Matches.Count == 0 || bracket.Matches.Any(m => m.Winner == null))
        {
            throw new InvalidOperationException("Cannot finalize tournament while matches are still incomplete.");
        }

        Match finalMatch = bracket.Matches
            .OrderByDescending(m => m.RoundNumber)
            .First();

        Team champion = finalMatch.Winner;

        if (champion.IsEliminated)
        {
            throw new InvalidOperationException($"Champion candidate '{champion.Name}' cannot be eliminated.");
        }

        return new TournamentCeremonyResult("Completed", champion, bracket.Matches.Count);
    }
}
