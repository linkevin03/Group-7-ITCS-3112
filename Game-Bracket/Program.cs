using System;
using System.Collections.Generic;
using System.Linq;
using Game_Bracket.Contracts;
using Game_Bracket.Domain;
using Game_Bracket.Service;

namespace Game_Bracket
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("   TOURNAMENT MANAGEMENT SYSTEM");
            Console.WriteLine("======================================\n");

            TournamentUser user = PromptForUserRole();
            TournamentReportStore reportStore = new TournamentReportStore();

            Console.WriteLine($"\nSigned in as {user.RoleName}.");

            if (!user.CanManageTournament)
            {
                string? report = reportStore.Load();
                if (report == null)
                {
                    Console.WriteLine(
                        "No tournament information is available yet. " +
                        "An organizer must add tournament information first.");
                    return;
                }

                Console.WriteLine("\n========== TOURNAMENT INFORMATION ==========");
                Console.WriteLine(report);
                return;
            }

            RunOrganizerWorkflow(reportStore);
        }

        static TournamentUser PromptForUserRole()
        {
            Console.WriteLine("Choose your role:");
            Console.WriteLine("1. Organizer - add and manage tournament information");
            Console.WriteLine("2. Spectator - view tournament information only");

            int choice = ReadInt("Role: ", 1, 2);
            return choice == 1 ? new Organizer() : new Spectator();
        }

        static void RunOrganizerWorkflow(TournamentReportStore reportStore)
        {
            // CORE SERVICES
            ITeamService teamService = new TeamService();
            IPlayerService playerService = new PlayerService();
            IMatchSchedulingService matchSchedulingService = new MatchSchedulingService();
            ITournamentProgressionService progressionService =
                new TournamentProgressionService();
            ILeaderboardService leaderboardService = new LeaderboardService();
            IAgentSelectionService agentSelectionService =
                new AgentSelectionService();

            BracketStateService bracketStateService = new BracketStateService();

            List<Player> allPlayers = new List<Player>();

            // ==========================================
            // 1. CREATE TEAMS
            // ==========================================

            Console.WriteLine("HOW MANY TEAMS ARE PARTICIPATING?");
            int teamCount = ReadInt("Number of teams: ", 2);

            for (int i = 0; i < teamCount; i++)
            {
                Console.WriteLine($"\nCreating Team {i + 1}");

                while (true)
                {
                    string name = ReadRequired("Enter team name: ");
                    string logo = ReadRequired("Enter team logo filename: ");

                    try
                    {
                        Team team = new Team(name, logo);
                        teamService.CreateTeam(team);

                        Console.WriteLine($"Team '{name}' created successfully.");
                        break;
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        Console.WriteLine("Please try another team name.\n");
                    }
                }
            }

            // ==========================================
            // 2. DISPLAY REGISTERED TEAMS
            // ==========================================

            Console.WriteLine("\n========== REGISTERED TEAMS ==========");

            foreach (Team team in teamService.GetAllTeams())
            {
                Console.WriteLine($"Team: {team.Name}");
                Console.WriteLine($"Logo: {team.Logo}");
                Console.WriteLine($"Wins: {team.Wins}");
                Console.WriteLine();
            }

            // ==========================================
            // 3. REGISTER PLAYERS AND ROSTERS
            // ==========================================

            Console.WriteLine("========== PLAYER REGISTRATION ==========");

            foreach (Team team in teamService.GetAllTeams())
            {
                Console.WriteLine($"\nRegistering players for {team.Name}");

                bool addAnother = true;

                while (addAnother)
                {
                    string name = ReadRequired("Player name: ");
                    string email = ReadRequired("Player email: ");

                    Console.WriteLine("Enter player statistics:");

                    int kills = ReadInt("Kills: ", 0);
                    int deaths = ReadInt("Deaths: ", 0);
                    int assists = ReadInt("Assists: ", 0);

                    try
                    {
                        PlayerStats stats = new FPSStats(
                            kills, deaths, assists);

                        Player player = new Player(name, email, stats);

                        playerService.CreatePlayer(player);

                        team.AddPlayer(player);
                        allPlayers.Add(player);

                        Console.WriteLine(
                            $"{name} successfully added to {team.Name}.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Registration failed: {ex.Message}");
                    }

                    Console.Write("\nAdd another player to this team? (y/n): ");
                    addAnother = ReadYesNo();
                }

                if (team.Roster.Count == 0)
                {
                    Console.WriteLine(
                        $"Warning: {team.Name} has no registered players.");
                }
            }

            // ==========================================
            // 4. CREATE TOURNAMENT BRACKET
            // ==========================================

            Console.WriteLine("\n========== TOURNAMENT SETUP ==========");

            IBracketType bracketType = new SingleEliminationType();

            Bracket tournamentBracket =
                matchSchedulingService.CreateBracket(
                    bracketType,
                    teamService.GetAllTeams());

            Console.WriteLine(
                $"Tournament bracket created with " +
                $"{tournamentBracket.Matches.Count} matches.");

            // ==========================================
            // 5. MATCH SCHEDULING
            // ==========================================

            Console.WriteLine("\n========== MATCH SCHEDULING ==========");

            foreach (var match in tournamentBracket.Matches)
            {
                Console.WriteLine(
                    $"\n{match.Team1.Name} vs {match.Team2.Name}");

                DateTime scheduledTime = ReadDateTime(
                    "Enter match date and time (MM/dd/yyyy HH:mm): ");

                matchSchedulingService.RescheduleMatch(
                    match, scheduledTime);

                Console.WriteLine(
                    $"Match scheduled for {match.StartTime}");
            }

            // ==========================================
            // 6. MAP POOL AND MAP VETO
            // ==========================================

            Console.WriteLine("\n========== MAP VETO ==========");

            int mapCount = ReadInt("How many maps are in the map pool? ", 3);

            List<Map> mapPool = new List<Map>();

            for (int i = 0; i < mapCount; i++)
            {
                Console.WriteLine($"\nMap {i + 1}");

                string mapName = ReadRequired("Map name: ");
                string mapLogo = ReadRequired("Map image filename: ");

                mapPool.Add(new Map(mapName, mapLogo));
            }

            IMapVetoService mapVetoService = new MapVetoService(
                mapPool.ToArray(),
                "BestOfOne",
                new MapVetoFactory());

            Console.WriteLine("\nRunning map veto...");
            mapVetoService.RunMapVeto();

            Console.WriteLine(
                $"Selected map: {mapVetoService.GetSelectedMap().Name}");

            // ==========================================
            // 7. AGENT SELECTION
            // ==========================================

            Console.WriteLine("\n========== VALORANT AGENT SELECTION ==========");

            List<Agent> agentPool = new List<Agent>();

            int agentCount = ReadInt(
                "How many agents should be available? ", 1);

            for (int i = 0; i < agentCount; i++)
            {
                Console.WriteLine($"\nAgent {i + 1}");

                string agentName = ReadRequired("Agent name: ");

                AgentRole role;

                while (true)
                {
                    Console.WriteLine(
                        "Available roles: Duelist, Controller, Initiator, Sentinel");

                    string roleInput = ReadRequired("Agent role: ");

                    if (Enum.TryParse(roleInput, true, out role)
                        && Enum.IsDefined(typeof(AgentRole), role))
                    {
                        break;
                    }

                    Console.WriteLine("Invalid agent role.");
                }

                string image = ReadRequired("Agent image filename: ");

                agentPool.Add(new Agent(agentName, role, image));
            }

            foreach (var match in tournamentBracket.Matches)
            {
                Console.WriteLine(
                    $"\nAgent selection for {match.Team1.Name} vs {match.Team2.Name}");

                SelectAgents(
                    agentSelectionService,
                    match,
                    match.Team1,
                    agentPool);

                SelectAgents(
                    agentSelectionService,
                    match,
                    match.Team2,
                    agentPool);
            }

            // ==========================================
            // 8. ENTER MATCH RESULTS
            // ==========================================

            Console.WriteLine("\n========== MATCH RESULTS ==========");

            foreach (var match in tournamentBracket.Matches)
            {
                Console.WriteLine(
                    $"\nMatch: {match.Team1.Name} vs {match.Team2.Name}");

                Console.WriteLine($"1. {match.Team1.Name}");
                Console.WriteLine($"2. {match.Team2.Name}");

                int winnerChoice = ReadInt(
                    "Enter the winning team (1 or 2): ", 1, 2);

                Team winner = winnerChoice == 1
                    ? match.Team1
                    : match.Team2;

                Team loser = winnerChoice == 1
                    ? match.Team2
                    : match.Team1;

                progressionService.RecordMatchResult(
                    match, winner, loser);

                Console.WriteLine(
                    $"Winner: {match.Winner.Name}");

                Console.WriteLine(
                    $"Eliminated: {loser.Name}");
            }

            // ==========================================
            // 9. DISPLAY AGENT SELECTIONS
            // ==========================================

            Console.WriteLine("\n========== LOCKED AGENTS ==========");

            foreach (var match in tournamentBracket.Matches)
            {
                Console.WriteLine(
                    $"\n{match.Team1.Name} vs {match.Team2.Name}");

                foreach (var selection in
                         agentSelectionService.GetSelectionsForMatch(match))
                {
                    Console.WriteLine(
                        $"{selection.Player.GetName()} - " +
                        $"{selection.SelectedAgent.Name} " +
                        $"({selection.SelectedAgent.Role})");
                }
            }

            // ==========================================
            // 10. MATCH DISPUTE OVERRIDE
            // ==========================================

            Console.WriteLine("\n========== MATCH DISPUTE ==========");

            Console.Write("Would you like to dispute a match? (y/n): ");

            if (ReadYesNo())
            {
                var completedMatches = tournamentBracket.Matches
                    .Where(m => m.Winner != null)
                    .ToList();

                if (completedMatches.Count > 0)
                {
                    for (int i = 0; i < completedMatches.Count; i++)
                    {
                        var m = completedMatches[i];

                        Console.WriteLine(
                            $"{i + 1}. {m.Team1.Name} vs {m.Team2.Name} " +
                            $"| Winner: {m.Winner.Name}");
                    }

                    int choice = ReadInt(
                        "Select match to dispute: ",
                        1, completedMatches.Count);

                    var disputedMatch = completedMatches[choice - 1];

                    Team previousWinner = disputedMatch.Winner;

                    Team newWinner = ReferenceEquals(
                        previousWinner, disputedMatch.Team1)
                        ? disputedMatch.Team2
                        : disputedMatch.Team1;

                    Console.WriteLine(
                        $"Changing winner from {previousWinner.Name} " +
                        $"to {newWinner.Name}.");

                    ICommand overrideCommand = new OverrideMatchCommand(
                        bracketStateService,
                        disputedMatch.RoundNumber,
                        newWinner.Name,
                        previousWinner.Name);

                    overrideCommand.Execute();

                    Console.WriteLine("Override executed.");

                    Console.Write("Rollback this override? (y/n): ");

                    if (ReadYesNo())
                    {
                        overrideCommand.Unexecute();
                        Console.WriteLine("Override rolled back.");
                    }
                }
                else
                {
                    Console.WriteLine("No completed matches to dispute.");
                }
            }

            // ==========================================
            // 11. LEADERBOARDS
            // ==========================================

            Console.WriteLine("\n========== TEAM STANDINGS ==========");

            var standings = leaderboardService.GetTeamStandings(
                teamService.GetAllTeams());

            foreach (var team in standings)
            {
                Console.WriteLine(
                    $"{team.Name} | Wins: {team.Wins} | " +
                    $"Eliminated: {team.IsEliminated}");
            }

            Console.WriteLine("\n========== PLAYER RANKINGS ==========");

            var rankings = leaderboardService.GetPlayerRankings(
                allPlayers, "Kills");

            foreach (var player in rankings)
            {
                Console.WriteLine(
                    $"{player.GetName()} | " +
                    $"Kills: {player.Stats.GetStatValue("Kills")}");
            }

            // ==========================================
            // 12. ROSTER SUBSTITUTION
            // ==========================================

            Console.WriteLine("\n========== ROSTER SUBSTITUTION ==========");

            Console.Write("Would you like to substitute a player? (y/n): ");

            if (ReadYesNo())
            {
                string teamName = ReadRequired("Enter team name: ");

                try
                {
                    Team team = teamService.GetTeamByName(teamName);

                    Console.WriteLine("Current roster:");

                    foreach (Player player in team.Roster)
                    {
                        Console.WriteLine(
                            $"{player.GetName()} | {player.GetEmail()}");
                    }

                    string oldEmail = ReadRequired(
                        "Enter the email of the player leaving: ");

                    Player oldPlayer = playerService.GetPlayerByEmail(
                        oldEmail);

                    Console.WriteLine("\nRegister replacement player:");

                    string newName = ReadRequired("Name: ");
                    string newEmail = ReadRequired("Email: ");

                    int kills = ReadInt("Kills: ", 0);
                    int deaths = ReadInt("Deaths: ", 0);
                    int assists = ReadInt("Assists: ", 0);

                    PlayerStats stats = new FPSStats(
                        kills, deaths, assists);

                    Player newPlayer = new Player(
                        newName, newEmail, stats);

                    playerService.CreatePlayer(newPlayer);

                    teamService.SubstitutePlayer(
                        teamName, oldPlayer, newPlayer);

                    allPlayers.Remove(oldPlayer);
                    allPlayers.Add(newPlayer);

                    Console.WriteLine(
                        $"{oldPlayer.GetName()} replaced by " +
                        $"{newPlayer.GetName()}.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Substitution failed: {ex.Message}");
                }
            }

            // ==========================================
            // 13. FINALIZE TOURNAMENT
            // ==========================================

            Console.WriteLine("\n========== GRAND CHAMPION CEREMONY ==========");

            var ceremony = progressionService.FinalizeTournament(
                tournamentBracket);

            Console.WriteLine($"Tournament Status: {ceremony.Status}");
            Console.WriteLine($"Matches Played: {ceremony.TotalMatches}");

            if (ceremony.Champion != null)
            {
                Console.WriteLine(
                    $"\nGRAND CHAMPION: {ceremony.Champion.Name}!");
            }

            reportStore.Save(BuildTournamentReport(
                teamService.GetAllTeams(),
                tournamentBracket,
                mapPool,
                mapVetoService.GetSelectedMap(),
                agentSelectionService,
                ceremony));

            Console.WriteLine(
                "Tournament information is now available to spectators.");
            Console.WriteLine("\nTournament completed.");

            Console.Write(
                "\nWould you like to export the tournament data as JSON? (y/n): ");
            if (ReadYesNo())
            {
                TournamentJsonExporter jsonExporter = new TournamentJsonExporter();
                string jsonPath = jsonExporter.Export(
                    teamService.GetAllTeams(),
                    tournamentBracket,
                    mapPool,
                    mapVetoService.GetSelectedMap(),
                    agentSelectionService,
                    ceremony);

                Console.WriteLine($"JSON tournament report saved to: {jsonPath}");
            }
        }

        // ==========================================
        // HELPER METHODS
        // ==========================================

        static string BuildTournamentReport(
            IEnumerable<Team> teams,
            Bracket bracket,
            IEnumerable<Map> mapPool,
            Map selectedMap,
            IAgentSelectionService agentSelectionService,
            TournamentCeremonyResult ceremony)
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine($"Tournament Status: {ceremony.Status}");
            report.AppendLine($"Matches Played: {ceremony.TotalMatches}");
            report.AppendLine();

            report.AppendLine("TEAMS AND ROSTERS");
            foreach (Team team in teams)
            {
                report.AppendLine(
                    $"{team.Name} | Logo: {team.Logo} | Wins: {team.Wins} | " +
                    $"Losses: {team.Losses} | Eliminated: {team.IsEliminated}");

                foreach (Player player in team.Roster)
                {
                    report.AppendLine(
                        $"  {player.GetName()} | " +
                        player.Stats.GetSummary());
                }
            }

            report.AppendLine();
            report.AppendLine("MATCHES");
            foreach (Match match in bracket.Matches)
            {
                string winner = match.Winner?.Name ?? "Not recorded";
                report.AppendLine(
                    $"Round {match.RoundNumber}: {match.Team1.Name} vs " +
                    $"{match.Team2.Name} | {match.StartTime} | Winner: {winner}");
                foreach (AgentSelection selection in
                         agentSelectionService.GetSelectionsForMatch(match))
                {
                    report.AppendLine(
                        $"  {selection.Player.GetName()} - " +
                        $"{selection.SelectedAgent.Name} " +
                        $"({selection.SelectedAgent.Role})");
                }
            }

            report.AppendLine();
            report.AppendLine("MAP POOL");
            foreach (Map map in mapPool)
            {
                report.AppendLine(map.GetMapDetails());
            }

            report.AppendLine($"Selected map: {selectedMap.GetMapDetails()}");

            report.AppendLine();
            report.AppendLine("FINAL STANDINGS");
            foreach (Team team in teams.OrderByDescending(team => team.Wins))
            {
                report.AppendLine(
                    $"{team.Name} | Wins: {team.Wins} | " +
                    $"Eliminated: {team.IsEliminated}");
            }

            if (ceremony.Champion != null)
            {
                report.AppendLine($"Grand Champion: {ceremony.Champion.Name}");
            }

            return report.ToString();
        }

        static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty.");
            }
        }

        static int ReadInt(string prompt, int minimum)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int result)
                    && result >= minimum)
                {
                    return result;
                }

                Console.WriteLine(
                    $"Please enter a valid number (minimum {minimum}).");
            }
        }

        static int ReadInt(string prompt, int minimum, int maximum)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int result)
                    && result >= minimum && result <= maximum)
                {
                    return result;
                }

                Console.WriteLine(
                    $"Please enter a number between {minimum} and {maximum}.");
            }
        }

        static bool ReadYesNo()
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim().ToLower();

                if (input == "y" || input == "yes")
                    return true;

                if (input == "n" || input == "no")
                    return false;

                Console.Write("Please enter y or n: ");
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (DateTime.TryParseExact(
                        Console.ReadLine(),
                        "MM/dd/yyyy HH:mm",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime result))
                {
                    return result;
                }

                Console.WriteLine(
                    "Invalid date. Example: 12/15/2026 18:30");
            }
        }

        static void SelectAgents(
            IAgentSelectionService agentSelectionService,
            Match match,
            Team team,
            List<Agent> agentPool)
        {
            Console.WriteLine($"\nAgent selection for {team.Name}");

            if (team.Roster.Count == 0)
            {
                Console.WriteLine("No players registered for this team.");
                return;
            }

            foreach (Player player in team.Roster)
            {
                bool selected = false;

                while (!selected)
                {
                    Console.WriteLine(
                        $"\nPlayer: {player.GetName()}");

                    Console.WriteLine("Available agents:");

                    for (int i = 0; i < agentPool.Count; i++)
                    {
                        Console.WriteLine(
                            $"{i + 1}. {agentPool[i].Name} " +
                            $"({agentPool[i].Role})");
                    }

                    int choice = ReadInt(
                        "Choose an agent: ",
                        1, agentPool.Count);

                    Agent selectedAgent = agentPool[choice - 1];

                    try
                    {
                        agentSelectionService.SelectAndLockAgent(
                            match,
                            team,
                            player,
                            selectedAgent);

                        Console.WriteLine(
                            $"{player.GetName()} locked in " +
                            $"{selectedAgent.Name}.");

                        selected = true;
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(
                            $"Agent selection rejected: {ex.Message}");

                        Console.WriteLine(
                            "Please select another agent.");
                    }
                }
            }
        }
    }
}