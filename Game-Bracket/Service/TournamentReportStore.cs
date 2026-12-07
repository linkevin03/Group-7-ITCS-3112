using System;
using System.IO;

namespace Game_Bracket.Service;

public sealed class TournamentReportStore
{
    private readonly string _reportPath;

    public TournamentReportStore()
    {
        string applicationDataPath = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);
        _reportPath = Path.Combine(
            applicationDataPath,
            "Game-Bracket",
            "tournament-report.txt");
    }

    public void Save(string report)
    {
        if (string.IsNullOrWhiteSpace(report))
        {
            throw new ArgumentException("Tournament report cannot be empty.", nameof(report));
        }

        string? directory = Path.GetDirectoryName(_reportPath);
        if (directory == null)
        {
            throw new InvalidOperationException("Tournament report path has no parent directory.");
        }

        Directory.CreateDirectory(directory);
        File.WriteAllText(_reportPath, report);
    }

    public string? Load()
    {
        return File.Exists(_reportPath)
            ? File.ReadAllText(_reportPath) : null;
    }
}
