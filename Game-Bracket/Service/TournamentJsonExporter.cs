using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Game_Bracket.Contracts;
using Game_Bracket.Domain;

namespace Game_Bracket.Service;

public sealed class TournamentJsonExporter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public string Export(
        IEnumerable<Team> teams,
        Bracket bracket,
        IEnumerable<Map> mapPool,
        Map selectedMap,
        IAgentSelectionService agentSelectionService,
        TournamentCeremonyResult ceremony)
    {
        ArgumentNullException.ThrowIfNull(teams);
        ArgumentNullException.ThrowIfNull(bracket);
        ArgumentNullException.ThrowIfNull(mapPool);
        ArgumentNullException.ThrowIfNull(selectedMap);
        ArgumentNullException.ThrowIfNull(agentSelectionService);
        ArgumentNullException.ThrowIfNull(ceremony);

        List<Team> teamList = teams.ToList();
        List<Map> mapList = mapPool.ToList();

        TournamentReport report = new()
        {
            GeneratedAtUtc = DateTime.UtcNow,
            Status = ceremony.Status,
            TotalMatches = ceremony.TotalMatches,
            Champion = ceremony.Champion?.Name,
            SelectedMap = CreateMapReport(selectedMap),
            MapPool = mapList.Select(CreateMapReport).ToList(),
            Teams = teamList.Select(CreateTeamReport).ToList(),
            MatchHistory = bracket.Matches
                .Select((match, index) => CreateMatchReport(
                    match, index + 1, agentSelectionService))
                .ToList()
        };

        string outputPath = Path.GetFullPath(
            Path.Combine(Environment.CurrentDirectory, "tournament-report.json"));
        string json = JsonSerializer.Serialize(report, SerializerOptions);
        File.WriteAllText(outputPath, json);

        return outputPath;
    }

    private static TeamReport CreateTeamReport(Team team)
    {
        return new TeamReport
        {
            Name = team.Name,
            Logo = team.Logo,
            Wins = team.Wins,
            Losses = team.Losses,
            IsEliminated = team.IsEliminated,
            Players = team.Roster.Select(player => new PlayerReport
            {
                Name = player.GetName(),
                Stats = CreateStatsReport(player.Stats)
            }).ToList()
        };
    }

    private static object CreateStatsReport(PlayerStats stats)
    {
        if (stats is FPSStats fpsStats)
        {
            return new FpsStatsReport
            {
                Kills = fpsStats.Kills,
                Deaths = fpsStats.Deaths,
                Assists = fpsStats.Assists,
                PerformanceScore = fpsStats.PerformanceScore,
                Headshots = fpsStats.Headshots,
                Adr = fpsStats.ADR,
                KastPercentage = fpsStats.KASTPercentage
            };
        }

        return new OtherStatsReport
        {
            Type = stats.GetType().Name,
            Summary = stats.GetSummary()
        };
    }

    private static MatchReport CreateMatchReport(
        Match match,
        int matchNumber,
        IAgentSelectionService agentSelectionService)
    {
        Team? loser = match.Winner == null
            ? null
            : ReferenceEquals(match.Winner, match.Team1)
                ? match.Team2
                : match.Team1;

        return new MatchReport
        {
            MatchNumber = matchNumber,
            RoundNumber = match.RoundNumber,
            StartTime = match.StartTime,
            Team1 = match.Team1.Name,
            Team2 = match.Team2.Name,
            Winner = match.Winner?.Name,
            Loser = loser?.Name,
            AgentSelections = agentSelectionService.GetSelectionsForMatch(match)
                .Select(selection => new AgentSelectionReport
                {
                    Player = selection.Player.GetName(),
                    Agent = selection.SelectedAgent.Name,
                    Role = selection.SelectedAgent.Role.ToString(),
                    IsLockedIn = selection.IsLockedIn
                })
                .ToList()
        };
    }

    private static MapReport CreateMapReport(Map map)
    {
        return new MapReport
        {
            Name = map.Name,
            ImagePath = map.ImagePath
        };
    }

    private sealed class TournamentReport
    {
        public DateTime GeneratedAtUtc { get; init; }
        public string Status { get; init; } = string.Empty;
        public int TotalMatches { get; init; }
        public string? Champion { get; init; }
        public MapReport SelectedMap { get; init; } = new();
        public List<MapReport> MapPool { get; init; } = new();
        public List<TeamReport> Teams { get; init; } = new();
        public List<MatchReport> MatchHistory { get; init; } = new();
    }

    private sealed class TeamReport
    {
        public string Name { get; init; } = string.Empty;
        public string Logo { get; init; } = string.Empty;
        public int Wins { get; init; }
        public int Losses { get; init; }
        public bool IsEliminated { get; init; }
        public List<PlayerReport> Players { get; init; } = new();
    }

    private sealed class PlayerReport
    {
        public string Name { get; init; } = string.Empty;
        public object Stats { get; init; } = new();
    }

    private sealed class FpsStatsReport
    {
        public string Type { get; init; } = "FPS";
        public int Kills { get; init; }
        public int Deaths { get; init; }
        public int Assists { get; init; }
        public int? PerformanceScore { get; init; }
        public int? Headshots { get; init; }
        public int? Adr { get; init; }
        public decimal? KastPercentage { get; init; }
    }

    private sealed class OtherStatsReport
    {
        public string Type { get; init; } = string.Empty;
        public string Summary { get; init; } = string.Empty;
    }

    private sealed class MatchReport
    {
        public int MatchNumber { get; init; }
        public int RoundNumber { get; init; }
        public DateTime StartTime { get; init; }
        public string Team1 { get; init; } = string.Empty;
        public string Team2 { get; init; } = string.Empty;
        public string? Winner { get; init; }
        public string? Loser { get; init; }
        public List<AgentSelectionReport> AgentSelections { get; init; } = new();
    }

    private sealed class AgentSelectionReport
    {
        public string Player { get; init; } = string.Empty;
        public string Agent { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public bool IsLockedIn { get; init; }
    }

    private sealed class MapReport
    {
        public string Name { get; init; } = string.Empty;
        public string ImagePath { get; init; } = string.Empty;
    }
}