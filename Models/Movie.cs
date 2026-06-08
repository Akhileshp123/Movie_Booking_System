namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class Movie : BaseEntity
{
    public string Title { get; set; } = "";
    public string Language { get; set; } = "";
    public int Duration { get; set; } = 0;
    public decimal TicketPrice { get; set; } = 0m;

    public Movie(
        int id,
        string title,
        string language,
        int duration,
        decimal ticketPrice)
    {
        Id = id;
        Title = title;
        Language = language;
        Duration = duration;
        TicketPrice = ticketPrice;
    }
}