using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class TheaterService
{
    private readonly string _theaterFilePath;
    private readonly List<Theater> _theaters = new();

    public TheaterService()
    {
        Directory.CreateDirectory("Theaters");
        _theaterFilePath = Path.Combine("Theaters", "theater.txt");
        EnsureTheaterFileExists();
        LoadTheaters();
    }

    public IReadOnlyList<Theater> GetAllTheaters() => _theaters.AsReadOnly();

    public Theater? GetTheaterById(int id) => _theaters.FirstOrDefault(t => t.Id == id);

    private void EnsureTheaterFileExists()
    {
        if (File.Exists(_theaterFilePath))
        {
            return;
        }

        var defaultTheaters = new[]
        {
            "1|PSX|Hyderabad",
            "2|Prasad|Hyderabad",
            "3|PVR|Bangalore",
            "4|INOX|Mumbai",
            "5|Cinepolis|Delhi"
        };

        File.WriteAllLines(_theaterFilePath, defaultTheaters);
    }

    private void LoadTheaters()
    {
        if (!File.Exists(_theaterFilePath))
        {
            return;
        }

        foreach (var line in File.ReadAllLines(_theaterFilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 3)
            {
                continue;
            }

            if (!int.TryParse(parts[0], out int id))
            {
                continue;
            }

            _theaters.Add(new Theater(id, parts[1], parts[2]));
        }
    }
}
