Dependency and Setup instructions:
No dependency just C#. You would need to download SQLite if we implemented some disk-based service like exporting statistics.

Usage Instructions (*There is a separate README file inside Game-Bracket folder*) :
1. Create teams: Enter the number of teams (minimum 2), then provide each team's unique name and logo filename.
2. View registered teams: Review the displayed list of teams, logos, and initial win counts.
3. Register players: For each team, enter player name, email, and initial kills, deaths, and assists; confirm whether to add more players (y/n).
4. Generate bracket: Let the system build a single-elimination bracket from registered teams and report total matches.
5. Schedule matches: Enter a date and time (MM/dd/yyyy HH:mm) for each bracket match.
6. Run map veto: Specify the map pool size, enter each map's name and image filename, and let the veto pick a map.
7. Select agents: Enter the available agent count, define each agent's name, role (Duelist, Controller, Initiator, Sentinel), and image filename, then lock in agents per player for each match.
8. Record match results: Choose winner 1 or 2 for each match to update wins, eliminations, and bracket progression.
9. View locked agents: Inspect the selected agents and roles per player for each match.
10. Handle disputes (optional): Answer y to pick a completed match, swap its winner via override, and optionally roll back (y/n) the override.
11. Check leaderboards: View team standings (wins and elimination status) and player rankings sorted by kills.
12. Substitute players (optional): Answer y, enter the team name and departing player's email, register a replacement player with stats, and complete the swap.
13. Finalize tournament: View final tournament status, total matches played, and the grand champion.

<img width="1922" height="978" alt="FinalProjectDemo" src="https://github.com/user-attachments/assets/f693589c-3b22-4ccb-86a0-96034f2a7849" />

