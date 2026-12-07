# Game Bracket
## Team Members
- Kevin Lin - linkevin03
- John Kim - JK-0096
- Greg Lowther - MightbetheG
- …
## Contributions
Kevin Lin:
-Initialize and Schedule Tournament Bracket
-Tournament Rule Set & Format Configuration
-Post-Match Telemetry & Bulk Stat Reporting
-Register Team and Manage Roster
-View Live Standings and Leaderboard

John Kim:
-Match Dispute Override & Bracket Rollback
-Roster Substitution & Player Transfer
-Match Rescheduling & Delay Adjustment
-Grand Champion Ceremony & Tournament Finalization

Greg Lowther:
-Map Pool Veto & Match Setup

Dependency and Setup instructions:
No additional dependencies are required; JSON export uses the .NET built-in serializer.

Usage Instructions:
1. Choose a role: Organizers can add and manage tournament information; spectators can only view information saved by an organizer.
2. Create teams: As an organizer, enter the number of teams (minimum 2), then provide each team's unique name and logo filename.
3. View registered teams: Review the displayed list of teams, logos, and initial win counts.
4. Register players: For each team, enter player name, email, and initial kills, deaths, and assists; confirm whether to add more players (y/n).
5. Generate bracket: Let the system build a single-elimination bracket from registered teams and report total matches.
6. Schedule matches: Enter a date and time (MM/dd/yyyy HH:mm) for each bracket match.
7. Run map veto: Specify the map pool size, enter each map's name and image filename, and let the veto pick a map.
8. Select agents: Enter the available agent count, define each agent's name, role (Duelist, Controller, Initiator, Sentinel), and image filename, then lock in agents per player for each match.
9. Record match results: Choose winner 1 or 2 for each match to update wins, eliminations, and bracket progression.
10. View locked agents: Inspect the selected agents and roles per player for each match.
11. Handle disputes (optional): Answer y to pick a completed match, swap its winner via override, and optionally roll back (y/n) the override.
12. Check leaderboards: View team standings (wins and elimination status) and player rankings sorted by kills.
13. Substitute players (optional): Answer y, enter the team name and departing player's email, register a replacement player with stats, and complete the swap.
14. Finalize tournament: View final tournament status, total matches played, and the grand champion. The completed tournament report is saved locally for spectator access on later runs.
15. Export JSON (optional): After tournament completion, answer y when prompted to save match history, teams, player statistics, map details, and agent selections to `tournament-report.json` in the application's current working directory.

<img width="1922" height="978" alt="FinalProjectDemo" src="https://github.com/user-attachments/assets/f693589c-3b22-4ccb-86a0-96034f2a7849" />



## Problem Statement
In competitive gaming tournaments, multiple teams compete to be the proclaimed best, however it is hard to 
keep track of which team is eliminated, who advances, who’s in the loser bracket, and which teams goes against each other. 
Organizers and teams spend a lot of time meeting, resolving scheduling conflicts, and drawing lots to create a structured competitive tournament. 
The domain requires managing match progression, win-loss records, and elimination rules across brackets. 
The proposed system must provide team matchups, time scheduling, tracking which team loses and can compete in the loser’s bracket. 
The system boundary includes generated team matchups, match schedules, and brackets for the winning/losing teams. 
Outside of the system boundary we exclude previous history that teams come with.

# Test 3 Memo
## Design Pattern Integration Reflection

### John Kim
#### Design-Pattern Selection and Justification
* **Selected Pattern:** Command Pattern
* **What it does:** It turns a user action like changing a match winner or fixing a mistake in the score into its own task. This keeps the button or menu click completely separate from the actual code that updates the tournament bracket.
* **Why we used it:** Makes changing match winners a cleaner process, and gives an easier way to undo mistakes/rollback the bracket if a match result is disputed.

### Kevin Lin
#### Design-Pattern Selection and Justification
- **Selected Pattern:** Strategy Pattern
- **Supported End-to-End Use Case:** Case 10 - Initialize and Schedule Tournament Bracket
- **Problem Motivated By:** Hardcoding tournament bracket algorithms (such as single elimination and future double-elimination formats) directly into the scheduling service using conditional `if/else` or `switch` statements, which leads to tight coupling and rigid code.
- **Why We Used It:** It encapsulates bracket generation algorithms into interchangeable strategy classes (`IBracketType`), adhering to the Open/Closed Principle. This allows new tournament formats to be added seamlessly without modifying core service logic (`MatchSchedulingService`).

### Greg Lowther
#### Design-Pattern Selection and Justification
* **Selected Pattern:** Factory Pattern
* **Explanation and Justification:** It generates a map veto rules object based on input provided by the organizer. This makes changing the veto rules based on match type easier to maintain and extend by focusing creation within the dedicated factory.
