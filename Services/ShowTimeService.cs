namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class ShowTimeService
{
    private readonly string _showTimeFilePath;
    private readonly List<ShowTimeEntry> _showTimeEntries = new();

    public ShowTimeService()
    {
        Directory.CreateDirectory("ShowTimes");
        _showTimeFilePath = Path.Combine("ShowTimes", "showtime.txt");
        EnsureShowTimeFileExists();
        LoadShowTimeEntries();
    }

    public IReadOnlyList<DateTime> GetShowTimes(int theaterId, int movieDurationMinutes)
    {
        var entry = _showTimeEntries.FirstOrDefault(e => e.TheaterId == theaterId);
        if (entry is null)
        {
            return Array.Empty<DateTime>();
        }

        var showTimes = new List<DateTime>();
        var nextTime = CombineDateAndTime(DateTime.Today, entry.StartTime);

        for (int i = 0; i < entry.ShowCount; i++)
        {
            showTimes.Add(nextTime);
            nextTime = nextTime.AddMinutes(movieDurationMinutes + entry.GapMinutes);
        }

        return showTimes.AsReadOnly();
    }

    private void EnsureShowTimeFileExists()
    {
        if (File.Exists(_showTimeFilePath))
        {
            return;
        }

        var defaultEntries = new[]
        {
            "1|06:00|4|10",
            "2|07:00|4|10",
            "3|09:00|4|10",
            "4|10:00|4|10",
            "5|11:00|4|10"
        };

        File.WriteAllLines(_showTimeFilePath, defaultEntries);
    }

    private void LoadShowTimeEntries()
    {
        if (!File.Exists(_showTimeFilePath))
        {
            return;
        }

        foreach (var line in File.ReadAllLines(_showTimeFilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 4)
            {
                continue;
            }

            if (!int.TryParse(parts[0], out int theaterId) ||
                !TimeSpan.TryParse(parts[1], out TimeSpan startTime) ||
                !int.TryParse(parts[2], out int showCount) ||
                !int.TryParse(parts[3], out int gapMinutes))
            {
                continue;
            }

            _showTimeEntries.Add(new ShowTimeEntry(theaterId, startTime, showCount, gapMinutes));
        }
    }

    private static DateTime CombineDateAndTime(DateTime date, TimeSpan time)
        => date.Date + time;
}

internal sealed class ShowTimeEntry
{
    public int TheaterId { get; }
    public TimeSpan StartTime { get; }
    public int ShowCount { get; }
    public int GapMinutes { get; }

    public ShowTimeEntry(int theaterId, TimeSpan startTime, int showCount, int gapMinutes)
    {
        TheaterId = theaterId;
        StartTime = startTime;
        ShowCount = showCount;
        GapMinutes = gapMinutes;
    }
}
