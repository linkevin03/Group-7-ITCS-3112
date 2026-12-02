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
    /// <param name="bracketType">
    /// The strategy defining the tournament format. Must not be null.
    /// </param>
    /// <param name="teams">
    /// The collection of participating teams. Must not be null and must contain a valid number of teams.
    /// </param>
    /// <returns>
    /// The newly created <see cref="Bracket"/> instance containing the initial schedule.
    /// </returns>
    Bracket CreateBracket(IBracketType bracketType, IEnumerable<Team> teams);

    /// <summary>
    /// Reschedules an existing match to a new time.
    /// </summary>
    /// <param name="match">
    /// The match to update. Must not be null.
    /// </param>
    /// <param name="newTime">
    /// The new start time to assign.
    /// </param>
    void RescheduleMatch(Match match, DateTime newTime);

    /// <summary>
    /// Adjusts a match's scheduled start time by a specified delay, optionally cascading to later matches in the bracket.
    /// </summary>
    /// <param name="match">
    /// The match to delay. Must not be null.
    /// </param>
    /// <param name="delay">
    /// The time offset to apply to the match's start time.
    /// </param>
    /// <param name="bracket">
    /// Optional bracket context when cascading delays to subsequent matches.
    /// </param>
    /// <param name="cascadeSubsequentMatches">
    /// When true, shifts later matches in the provided bracket by the same delay.
    /// </param>
    void AdjustMatchDelay(Match match, TimeSpan delay, Bracket bracket = null, bool cascadeSubsequentMatches = false);
}
