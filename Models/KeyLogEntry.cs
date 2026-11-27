namespace YMH219_KeyEventLogger.Models;

public class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public string EventType { get; }
    public Keys KeyCode { get; }
    public string KeyName { get; }
    public string Modifiers { get; }

    public KeyLogEntry(Keys keyCode, string eventType, Keys modifiers)
    {
        Timestamp = DateTime.Now;
        KeyCode = keyCode;
        EventType = eventType;
        KeyName = keyCode.ToString();
        Modifiers = modifiers == Keys.None ? "Yok" : modifiers.ToString();
    }

    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] | {EventType,-7} | Tuş: {KeyName,-15} | Modifikatör: {Modifiers}";
    }
}