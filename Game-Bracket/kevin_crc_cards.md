## **Use Case 1: Initialize and Schedule Tournament Bracket**

**Class: Program**

Responsibilities:

- Start the tournament setup workflow.
- Retrieve registered teams.
- Create the bracket type.
- Request match dates and times from the organizer.
- Display the generated bracket and schedule.

Collaborators:

- TeamService
- MatchSchedulingService
- SingleEliminationType
- Bracket

**Class: MatchSchedulingService**

Responsibilities:

- Generate a tournament bracket.
- Store created brackets.
- Reschedule individual matches.
- Coordinate bracket generation with the selected bracket type.

Collaborators:

- IBracketType
- Bracket
- Match
- Team

**Class: SingleEliminationType**

Responsibilities:

- Validate that at least two teams are available.
- Randomize team seedings.
- Generate first-round match pairings.
- Provide the single-elimination bracket format.

Collaborators:

- IBracketType
- Team
- Match

**Class: Bracket**

Responsibilities:

- Store the selected bracket type.
- Store the matches belonging to the bracket.
- Validate that a valid bracket type and matches are provided.

Collaborators:

- IBracketType
- Match
- Team

**Class: Match**

Responsibilities:

- Store the teams competing in a match.
- Store the scheduled match date and time.
- Update the match schedule.
- Store the winning team.

Collaborators:

- Team
- MatchSchedulingService
- TournamentProgressionService

## **Use Case 2: Tournament Rule Set and Format Configuration**

**Class: Program**

Responsibilities:

- Initialize the tournament format.
- Create a SingleEliminationType object.
- Pass the bracket type and registered teams to the scheduling service.
- Display the generated bracket.

Collaborators:

- SingleEliminationType
- MatchSchedulingService
- TeamService

**Class: IBracketType**

Responsibilities:

- Define the contract for tournament bracket formats.
- Require implementations to generate matches.
- Provide a common interface for different bracket types.

Collaborators:

- SingleEliminationType
- Match
- Team
- MatchSchedulingService

**Class: SingleEliminationType**

Responsibilities:

- Implement the bracket-generation contract.
- Validate the number of participating teams.
- Randomize team seedings.
- Generate first-round matchups.

Collaborators:

- IBracketType
- Team
- Match
- MatchSchedulingService

**Class: MatchSchedulingService**

Responsibilities:

- Receive the selected bracket type.
- Request match generation from the bracket type.
- Create and store the resulting bracket.

Collaborators:

- IBracketType
- Bracket
- Match
- Team

## **Use Case 3: Post-Match Telemetry and Bulk Stat Reporting**

**Class: Program**

Responsibilities:

- Collect the winning team from the organizer.
- Identify the winning and losing teams.
- Send the match result to the progression service.
- Collect player statistics during registration.
- Display match results.

Collaborators:

- TournamentProgressionService
- Match
- Team
- FPSStats

**Class: TournamentProgressionService**

Responsibilities:

- Validate match results.
- Verify that the winner and loser are opposing teams.
- Record the winning team.
- Update team win and loss records.
- Eliminate the losing team.

Collaborators:

- Match
- Team
- Bracket

**Class: Match**

Responsibilities:

- Store the participating teams.
- Record the winning team.
- Provide match information to the progression service.

Collaborators:

- Team
- TournamentProgressionService

**Class: Team**

Responsibilities:

- Track team wins.
- Track team losses.
- Track elimination status.
- Update team records after a match.

Collaborators:

- TournamentProgressionService
- Match
- Player

**Class: FPSStats**

Responsibilities:

- Store player kills, deaths, and assists.
- Record additional match statistics.
- Calculate and return individual statistic values.
- Provide a summary of player statistics.

Collaborators:

- Player
- LeaderboardService
- Program

## **Use Case 4: Register Team and Manage Roster**

**Class: Program**

Responsibilities:

- Collect team information from the organizer.
- Create team objects.
- Collect player information.
- Create player objects and their statistics.
- Add registered players to their team's roster.

Collaborators:

- TeamService
- PlayerService
- Team
- Player
- FPSStats

**Class: TeamService**

Responsibilities:

- Create new teams.
- Validate team information.
- Prevent duplicate team names.
- Store registered teams.
- Return the registered teams.

Collaborators:

- Team
- Program

**Class: PlayerService**

Responsibilities:

- Register new players.
- Validate player information.
- Prevent duplicate player email addresses.
- Store registered players.

Collaborators:

- Player
- Program

**Class: Team**

Responsibilities:

- Store the team's name and logo.
- Maintain the team's player roster.
- Add players to the roster.
- Track team wins, losses, and elimination status.

Collaborators:

- Player
- TeamService
- TournamentProgressionService

**Class: Player**

Responsibilities:

- Store player information, including name and email.
- Maintain the player's statistics.
- Provide player information to other services.

Collaborators:

- Team
- PlayerService
- FPSStats
- LeaderboardService

**Class: FPSStats**

Responsibilities:

- Store a player's kills, deaths, and assists.
- Record and retrieve player statistics.
- Provide a summary of player performance.

Collaborators:

- Player
- Program
- LeaderboardService

## **Use Case 5: View Live Standings and Leaderboard**

**Class: Program**

Responsibilities:

- Request team standings.
- Request player rankings.
- Retrieve registered teams and players.
- Display the standings and leaderboard.

Collaborators:

- TeamService
- LeaderboardService
- Team
- Player

**Class: LeaderboardService**

Responsibilities:

- Generate team standings.
- Sort teams by number of wins.
- Prioritize active teams over eliminated teams when wins are tied.
- Generate player rankings based on a selected statistic.
- Sort players by their statistic values.

Collaborators:

- Team
- Player
- FPSStats

**Class: TeamService**

Responsibilities:

- Maintain the registered team collection.
- Return all registered teams for standings calculations.

Collaborators:

- Team
- LeaderboardService
- Program

**Class: Player**

Responsibilities:

- Store player information.
- Provide access to the player's statistics.

Collaborators:

- FPSStats
- LeaderboardService
- Program

**Class: FPSStats**

Responsibilities:

- Return the requested statistic value.
- Provide kills, deaths, and assists for player rankings.

Collaborators:

- Player
- LeaderboardService

**Implementation Note:** The tournament format configuration use case is only partially implemented because the current program uses single elimination directly instead of allowing the organizer to select a format. 
The post-match telemetry and bulk stat reporting use case is also partially implemented because bulk reporting and automatic post-match stat collection are not currently available.