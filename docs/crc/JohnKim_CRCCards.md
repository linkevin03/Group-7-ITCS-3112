# CRC CARD END-TO-END USE CASES - JOHN KIM
**Class / Interface - Responsibility - Collaborator | Team: Group 7**

---

## Use Case 2: Match Rescheduling & Delay Adjustment

| CRC CARD 1 | Class / Interface: `Program` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Prompt organizer for match schedule date/time (`MM/dd/yyyy HH:mm`) via `ReadDateTime`.<br>2. Invoke `matchSchedulingService.RescheduleMatch(...)` for each match in `tournamentBracket.Matches`.<br>3. Display updated `match.StartTime` confirmations to the console. | 1. `IMatchSchedulingService`<br>2. `MatchSchedulingService`<br>3. `Bracket`<br>4. `Match` |

| CRC CARD 2 | Class / Interface: `IMatchSchedulingService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Define contract method `RescheduleMatch(Match match, DateTime newTime)`.<br>2. Define contract method `AdjustMatchDelay(Match match, TimeSpan delay, Bracket? bracket, bool cascadeSubsequentMatches)`. | 1. `MatchSchedulingService`<br>2. `Match`<br>3. `Bracket` |

| CRC CARD 3 | Class / Interface: `MatchSchedulingService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Validate non-null `match` arguments before modifying schedule times.<br>2. Update a single match's scheduled start time via `RescheduleMatch`.<br>3. Shift a match's `StartTime` by a `TimeSpan` delay and optionally cascade to later bracket matches (`StartTime >= originalStartTime`) via `AdjustMatchDelay`. | 1. `IMatchSchedulingService`<br>2. `Match`<br>3. `Bracket`<br>4. `Program` |

| CRC CARD 4 | Class / Interface: `Match` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Store and expose scheduled start time (`StartTime`) and competing teams (`Team1`, `Team2`).<br>2. Update scheduled start time when `UpdateSchedule(DateTime)` is invoked. | 1. `MatchSchedulingService`<br>2. `Bracket`<br>3. `Program` |

| CRC CARD 5 | Class / Interface: `Bracket` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Store and expose the `Matches` collection iterated during scheduling and cascading delay adjustments. | 1. `MatchSchedulingService`<br>2. `Match`<br>3. `Program` |

---

## Use Case 3: Match Dispute Override & Bracket Rollback

| CRC CARD 6 | Class / Interface: `Program` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Prompt organizer to select a completed match (`Winner != null`) to dispute and determine previous vs. replacement winner.<br>2. Instantiate `OverrideMatchCommand` with `bracketStateService`, `disputedMatch.RoundNumber`, `newWinner.Name`, and `previousWinner.Name`.<br>3. Call `overrideCommand.Execute()` and optionally `overrideCommand.Unexecute()` if the organizer confirms rollback. | 1. `ICommand`<br>2. `OverrideMatchCommand`<br>3. `BracketStateService`<br>4. `Bracket` / `Match` / `Team` |

| CRC CARD 7 | Class / Interface: `ICommand` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Define `Execute()` method to perform an encapsulated bracket action.<br>2. Define `Unexecute()` method to roll back/undo an executed bracket action. | 1. `OverrideMatchCommand`<br>2. `Program` |

| CRC CARD 8 | Class / Interface: `OverrideMatchCommand` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Encapsulate `_bracketService`, `_matchId`, `_newWinnerId`, and `_previousWinnerId` for rollback support.<br>2. Delegate winner override execution to `BracketStateService.UpdateMatchWinner(...)` in `Execute()`.<br>3. Delegate state rollback to `BracketStateService.RestorePreviousState(...)` in `Unexecute()`. | 1. `ICommand`<br>2. `BracketStateService`<br>3. `Program` |

| CRC CARD 9 | Class / Interface: `BracketStateService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Update a disputed match's winner and log downstream round recalculation via `UpdateMatchWinner`.<br>2. Restore the original match winner when an override is rolled back via `RestorePreviousState`. | 1. `OverrideMatchCommand`<br>2. `Program` |

| CRC CARD 10 | Class / Interface: `Match` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Expose `Winner`, `RoundNumber`, `Team1`, and `Team2` so completed matches can be filtered and disputed. | 1. `Bracket`<br>2. `Team`<br>3. `Program` |

| CRC CARD 11 | Class / Interface: `Team` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Provide team identifier (`Name`) for previous and replacement winner selection and console output. | 1. `Match`<br>2. `Program` |

---

## Use Case 4: Roster Substitution & Player Transfer

| CRC CARD 12 | Class / Interface: `Program` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Prompt organizer for target team name, departing player's email, and replacement player details (`name`, `email`, `kills`, `deaths`, `assists`).<br>2. Coordinate `playerService.CreatePlayer(...)`, `teamService.SubstitutePlayer(...)`, and `allPlayers` list updates while handling `InvalidOperationException`. | 1. `ITeamService` / `TeamService`<br>2. `IPlayerService` / `PlayerService`<br>3. `Team` / `Player` / `FPSStats` |

| CRC CARD 13 | Class / Interface: `ITeamService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Define contract operations for team lookup (`GetTeamByName`), roster substitution (`SubstitutePlayer`), and cross-team player transfer (`TransferPlayer`). | 1. `TeamService`<br>2. `Team`<br>3. `Player` |

| CRC CARD 14 | Class / Interface: `TeamService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Validate non-null outgoing/incoming players and verify target team is not eliminated (`!team.IsEliminated`).<br>2. Swap outgoing and incoming players on the team roster via `RemovePlayer` and `AddPlayer` (`SubstitutePlayer`).<br>3. Support transferring players between two active, non-eliminated teams (`TransferPlayer`). | 1. `ITeamService`<br>2. `Team`<br>3. `Player`<br>4. `Program` |

| CRC CARD 15 | Class / Interface: `IPlayerService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Define contract operations for registering (`CreatePlayer`), retrieving (`GetPlayerByEmail`, `GetAllPlayers`), and deleting (`DeletePlayer`) players. | 1. `PlayerService`<br>2. `Player` |

| CRC CARD 16 | Class / Interface: `PlayerService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Validate non-null player instances and enforce case-insensitive unique player emails (`CreatePlayer`).<br>2. Look up registered players by email (`GetPlayerByEmail`) or return all players (`GetAllPlayers`). | 1. `IPlayerService`<br>2. `Player`<br>3. `Program` |

| CRC CARD 17 | Class / Interface: `Team` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Track team eligibility (`IsEliminated`) and active `Roster`.<br>2. Remove departing player (`RemovePlayer`) and add replacement player (`AddPlayer`). | 1. `TeamService`<br>2. `Player`<br>3. `Program` |

| CRC CARD 18 | Class / Interface: `Player` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Store player identity (`Name`, `Email`) and performance statistics (`Stats`).<br>2. Expose `GetName()` and `GetEmail()` for roster lookup and confirmation display. | 1. `PlayerService`<br>2. `TeamService`<br>3. `Team`<br>4. `PlayerStats` / `FPSStats` |

| CRC CARD 19 | Class / Interface: `PlayerStats` / `FPSStats` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Encapsulate and initialize replacement player combat statistics (`kills`, `deaths`, `assists`). | 1. `Player`<br>2. `Program` |

---

## Use Case 5: Grand Champion Ceremony & Tournament Finalization

| CRC CARD 20 | Class / Interface: `Program` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Invoke `progressionService.FinalizeTournament(tournamentBracket)` and print tournament status, matches played, and Grand Champion.<br>2. Save final report via `reportStore.Save(BuildTournamentReport(...))` and optionally export JSON via `TournamentJsonExporter.Export(...)`. | 1. `ITournamentProgressionService`<br>2. `TournamentProgressionService`<br>3. `TournamentCeremonyResult`<br>4. `TournamentReportStore`<br>5. `TournamentJsonExporter` |

| CRC CARD 21 | Class / Interface: `ITournamentProgressionService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Define contract operations `RecordMatchResult`, `AdvanceBracket`, and `FinalizeTournament(Bracket bracket)`. | 1. `TournamentProgressionService`<br>2. `Bracket`<br>3. `TournamentCeremonyResult` |

| CRC CARD 22 | Class / Interface: `TournamentProgressionService` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Validate that `bracket` is non-null, non-empty, and all matches have a recorded `Winner`.<br>2. Identify final round match (`OrderByDescending(m => m.RoundNumber).First()`), retrieve `champion`, and verify `!champion.IsEliminated`.<br>3. Instantiate and return `TournamentCeremonyResult("Completed", champion, bracket.Matches.Count)`. | 1. `ITournamentProgressionService`<br>2. `Bracket`<br>3. `Match`<br>4. `Team`<br>5. `TournamentCeremonyResult` |

| CRC CARD 23 | Class / Interface: `TournamentCeremonyResult` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Store immutable finalization outcomes: `Status`, `Champion` (`Team`), and `TotalMatches`. | 1. `TournamentProgressionService`<br>2. `Program`<br>3. `Team` |

| CRC CARD 24 | Class / Interface: `Bracket` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Provide the full `Matches` collection for completion validation, final round lookup, and report generation. | 1. `TournamentProgressionService`<br>2. `Match`<br>3. `Program` |

| CRC CARD 25 | Class / Interface: `Match` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Provide `RoundNumber`, competing teams (`Team1`, `Team2`), `StartTime`, and recorded `Winner` for final round identification and report formatting. | 1. `TournamentProgressionService`<br>2. `Bracket`<br>3. `Team`<br>4. `Program` |

| CRC CARD 26 | Class / Interface: `Team` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Expose `IsEliminated` for champion eligibility validation and `Name`, `Wins`, `Losses`, and `Roster` for final standings and report output. | 1. `TournamentProgressionService`<br>2. `TournamentCeremonyResult`<br>3. `Program` |

| CRC CARD 27 | Class / Interface: `TournamentReportStore` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Persist the formatted tournament report string (`Save`) so spectators can view completed tournament results on subsequent runs (`Load`). | 1. `Program` |

| CRC CARD 28 | Class / Interface: `TournamentJsonExporter` |
| :--- | :--- |
| **RESPONSIBILITIES** | **COLLABORATORS / DEPENDENCIES** |
| 1. Serialize and export teams, bracket matches, map details, agent selections, and ceremony results to `tournament-report.json` (`Export`). | 1. `Program`<br>2. `TournamentCeremonyResult`<br>3. `Bracket`<br>4. `Team` / `Map` / `IAgentSelectionService` |
