using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class MovieService
{
    private readonly string _movieFilePath;
    private readonly List<Movie> _movies = new();

    public MovieService()
    {
        Directory.CreateDirectory("Movies");
        _movieFilePath = Path.Combine("Movies", "movie.txt");
        EnsureMovieFileExists();
        LoadMovies();
    }

    public IReadOnlyList<Movie> GetAllMovies() => _movies.AsReadOnly();

    public Movie? GetMovieById(int id) => _movies.FirstOrDefault(m => m.Id == id);

    private void EnsureMovieFileExists()
    {
        if (File.Exists(_movieFilePath))
        {
            return;
        }

        var defaultMovies = new[]
        {
            "1|OG|Telugu|180|150",
            "2|Bahubali|Telugu|170|200",
            "3|Avatar|English|162|250",
            "4|Dangal|Hindi|161|180",
            "5|Interstellar|English|169|220"
        };

        File.WriteAllLines(_movieFilePath, defaultMovies);
    }

    private void LoadMovies()
    {
        if (!File.Exists(_movieFilePath))
        {
            return;
        }

        foreach (var line in File.ReadAllLines(_movieFilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 5)
            {
                continue;
            }

            if (!int.TryParse(parts[0], out int id) || !int.TryParse(parts[3], out int duration) || !decimal.TryParse(parts[4], out decimal price))
            {
                continue;
            }

            _movies.Add(new Movie(id, parts[1], parts[2], duration, price));
        }
    }
}
