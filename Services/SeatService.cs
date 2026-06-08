using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class SeatService
{
    private readonly string _seatsDirectory;

    public SeatService()
    {
        _seatsDirectory = Path.Combine("Seats");
        Directory.CreateDirectory(_seatsDirectory);
    }

    public Dictionary<string, bool> GetSeatStatusForCategory(Theater theater, SeatCategory category, Movie movie, DateTime showTime)
    {
        var allSeats = LoadSeatStatuses(theater, movie, showTime);
        var categorySeats = GetTheaterSeatLayout(theater).TryGetValue(category, out var seats)
            ? seats
            : Array.Empty<string>();

        return categorySeats.ToDictionary(seat => seat, seat => allSeats.TryGetValue(seat, out var available) && available);
    }

    public void ReserveSeats(Theater theater, SeatCategory category, Movie movie, DateTime showTime, IReadOnlyCollection<string> selectedSeats)
    {
        var seatStatuses = LoadSeatStatuses(theater, movie, showTime);
        foreach (var seat in selectedSeats)
        {
            if (seatStatuses.ContainsKey(seat))
            {
                seatStatuses[seat] = false;
            }
        }

        SaveSeatStatuses(GetSeatFilePath(theater, movie, showTime), seatStatuses);
    }

    private Dictionary<string, bool> LoadSeatStatuses(Theater theater, Movie movie, DateTime showTime)
    {
        string seatFilePath = GetSeatFilePath(theater, movie, showTime);
        if (!File.Exists(seatFilePath))
        {
            InitializeSeatFile(seatFilePath, theater);
        }

        return LoadSeatStatusesFromFile(seatFilePath);
    }

    private void InitializeSeatFile(string path, Theater theater)
    {
        var layout = GetTheaterSeatLayout(theater);
        var lines = layout.SelectMany(kvp => kvp.Value.Select(seat => $"{seat}|Available")).ToArray();
        File.WriteAllLines(path, lines);
    }

    private Dictionary<string, bool> LoadSeatStatusesFromFile(string path)
    {
        var statuses = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 2)
            {
                continue;
            }

            string seat = parts[0].Trim();
            string status = parts[1].Trim();
            statuses[seat] = status.Equals("Available", StringComparison.OrdinalIgnoreCase);
        }

        return statuses;
    }

    private void SaveSeatStatuses(string path, Dictionary<string, bool> seatStatuses)
    {
        var lines = seatStatuses.Select(kvp => $"{kvp.Key}|{(kvp.Value ? "Available" : "Booked")}").ToArray();
        File.WriteAllLines(path, lines);
    }

    private string GetSeatFilePath(Theater theater, Movie movie, DateTime showTime)
    {
        string safeShowTime = showTime.ToString("yyyyMMddHHmm");
        return Path.Combine(_seatsDirectory, $"show_{theater.Id}_{movie.Id}_{safeShowTime}.txt");
    }

    private IReadOnlyDictionary<SeatCategory, string[]> GetTheaterSeatLayout(Theater theater)
    {
        return theater.Id switch
        {
            1 => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6", "E7", "E8", "E9", "E10" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" }
            },
            2 => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6", "E7", "E8" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" }
            },
            3 => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6", "E7", "E8" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6" }
            },
            4 => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6", "E7", "E8", "E9", "E10" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" }
            },
            5 => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8" }
            },
            _ => new Dictionary<SeatCategory, string[]>
            {
                [SeatCategory.Recliner] = new[] { "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10" },
                [SeatCategory.Exclusive] = new[] { "E1", "E2", "E3", "E4", "E5", "E6", "E7", "E8", "E9", "E10" },
                [SeatCategory.Classic] = new[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" }
            }
        };
    }
}
