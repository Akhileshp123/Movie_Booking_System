using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class ShowService
{
    private readonly string _showFilePath;
    private readonly List<Show> _shows = new();

    public ShowService(MovieService movieService, TheaterService theaterService)
    {
        Directory.CreateDirectory("Shows");
        _showFilePath = Path.Combine("Shows", "show.txt");
        EnsureShowFileExists();
        LoadShows(movieService, theaterService);
    }

    public IReadOnlyList<Show> GetShowsForMovie(int movieId)
        => _shows.Where(s => s.Movie.Id == movieId).ToList().AsReadOnly();

    public IReadOnlyList<Theater> GetTheatersForMovie(int movieId)
        => _shows.Where(s => s.Movie.Id == movieId)
                 .Select(s => s.Theater)
                 .Distinct()
                 .ToList()
                 .AsReadOnly();

    public Show? GetShowById(int id) => _shows.FirstOrDefault(s => s.Id == id);

    private void EnsureShowFileExists()
    {
        if (File.Exists(_showFilePath))
        {
            return;
        }

        var defaultShows = new[]
        {
            "1|1|1|2026-06-07T14:00:00",
            "2|1|2|2026-06-07T17:00:00",
            "3|2|1|2026-06-07T15:30:00",
            "4|2|3|2026-06-07T19:00:00",
            "5|3|4|2026-06-07T13:00:00",
            "6|4|5|2026-06-07T16:00:00",
            "7|5|3|2026-06-07T20:00:00"
        };

        File.WriteAllLines(_showFilePath, defaultShows);
    }

    private void LoadShows(MovieService movieService, TheaterService theaterService)
    {
        if (!File.Exists(_showFilePath))
        {
            return;
        }

        foreach (var line in File.ReadAllLines(_showFilePath))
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

            if (!int.TryParse(parts[0], out int id) ||
                !int.TryParse(parts[1], out int movieId) ||
                !int.TryParse(parts[2], out int theaterId) ||
                !DateTime.TryParse(parts[3], out DateTime showTime))
            {
                continue;
            }

            var movie = movieService.GetMovieById(movieId);
            var theater = theaterService.GetTheaterById(theaterId);
            if (movie is null || theater is null)
            {
                continue;
            }

            _shows.Add(new Show(id, movie, theater, showTime));
        }
    }
}
