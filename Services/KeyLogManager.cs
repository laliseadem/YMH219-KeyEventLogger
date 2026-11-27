using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services;

public class KeyLogManager
{
    private readonly List<KeyLogEntry> _entries = new();
    private readonly Dictionary<string, int> _keyFrequencies = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyLogEntry> Entries => _entries.AsReadOnly();
    public int TotalKeyCount => _entries.Count;

    public void StartRecording()
    {
        IsRecording = true;
    }

    public void StopRecording()
    {
        IsRecording = false;
    }

    public KeyLogEntry? RecordEvent(Keys keyCode, string eventType, Keys modifiers)
    {
        if (!IsRecording)
            return null;

        var entry = new KeyLogEntry(keyCode, eventType, modifiers);
        _entries.Add(entry);

        if (eventType == "KeyDown")
        {
            if (_keyFrequencies.ContainsKey(entry.KeyName))
                _keyFrequencies[entry.KeyName]++;
            else
                _keyFrequencies[entry.KeyName] = 1;
        }

        return entry;
    }

    public void Clear()
    {
        _entries.Clear();
        _keyFrequencies.Clear();
    }

    public string GetMostFrequentKeySummary()
    {
        if (_keyFrequencies.Count == 0)
            return "Henüz kayıt yok";

        var top = _keyFrequencies.OrderByDescending(kvp => kvp.Value).First();
        return $"{top.Key} ({top.Value} kez)";
    }
}