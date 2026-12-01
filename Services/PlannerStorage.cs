using System.IO;
using System.Text.Json;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public sealed class PlannerStorage
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StudentPlanner", "planner-data.json");

    public PlannerData Load()
    {
        if (!File.Exists(_filePath)) return new PlannerData();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<PlannerData>(json, Options) ?? new PlannerData();
    }

    public void Save(PlannerData data)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);
        var temporaryPath = _filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(data, Options));
        File.Move(temporaryPath, _filePath, true);
    }
}
