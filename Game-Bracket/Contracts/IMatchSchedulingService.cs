using System;
using System.Collections.Generic;
using Game_Bracket.Domain;

namespace Game_Bracket.Contracts;

/// <summary>
/// Defines service operations for creating brackets and managing match schedules.
/// </summary>
public interface IMatchSchedulingService
{
    /// <summary>
    /// Creates a new tournament bracket using the specified bracket type and teams.
    /// </summary>
    Bracket CreateBracket(IBracketType bracketType, IEnumerable<Team> teams);

    /// <summary>
    /// Reschedules an existing match to a new time.
    /// </summary>
    void RescheduleMatch(Match match, DateTime newTime);

    /// <summary>
    /// Adjusts a match's scheduled start time by a specified delay, optionally cascading to later matches in the bracket.
    /// </summary>
    void AdjustMatchDelay(Match match, TimeSpan delay, Bracket? bracket = null, bool cascadeSubsequentMatches = false);
}
