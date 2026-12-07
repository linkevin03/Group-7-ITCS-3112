using System;

namespace Game_Bracket.Domain;

public class FPSStats : PlayerStats
{
    private int? _performanceScore;
    private int? _headshots;
    private int? _adr;
    private decimal? _kastPercentage;

    public int Kills { get; private set; }
    public int Deaths { get; private set; }
    public int Assists { get; private set; }

    public int? PerformanceScore
    {
        get => _performanceScore;
        set
        {
            if (value is < 0 or > 500)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Performance score must be between 0 and 500.");
            }

            _performanceScore = value;
        }
    }

    public int? Headshots
    {
        get => _headshots;
        set
        {
            if (value is < 0 or > 200)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Headshots must be between 0 and 200.");
            }

            _headshots = value;
        }
    }

    public int? ADR
    {
        get => _adr;
        set
        {
            if (value is < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Average damage per round cannot be negative.");
            }

            _adr = value;
        }
    }

    public decimal? KASTPercentage
    {
        get => _kastPercentage;
        set
        {
            if (value is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "KAST percentage must be between 0 and 100.");
            }

            _kastPercentage = value;
        }
    }

    public FPSStats(int kills = 0, int deaths = 0, int assists = 0)
    {
        if (kills < 0 || deaths < 0 || assists < 0)
        {
            throw new ArgumentException("Stats cannot be negative.");
        }

        Kills = kills;
        Deaths = deaths;
        Assists = assists;
    }

    public void RecordMatchStats(int kills, int deaths, int assists)
    {
        if (kills < 0 || deaths < 0 || assists < 0)
        {
            throw new ArgumentException("Match stats cannot be negative.");
        }

        Kills += kills;
        Deaths += deaths;
        Assists += assists;
    }

    public override int GetStatValue(string statName)
    {
        return statName?.ToLowerInvariant() switch
        {
            "kills" => Kills,
            "deaths" => Deaths,
            "assists" => Assists,
            "performance score" => PerformanceScore ?? 0,
            "headshots" => Headshots ?? 0,
            "adr" or "average damage per round" => ADR ?? 0,
            _ => 0
        };
    }

    public override string GetSummary()
    {
        string kast = KASTPercentage is decimal percentage
            ? $"{percentage}%"
            : "Not recorded";

        return $"Kills: {Kills}, Deaths: {Deaths}, Assists: {Assists}, " +
               $"Performance Score: {PerformanceScore?.ToString() ?? "Not recorded"}, " +
               $"Headshots: {Headshots?.ToString() ?? "Not recorded"}, " +
               $"ADR: {ADR?.ToString() ?? "Not recorded"}, " +
               $"KAST: {kast}";
    }
}