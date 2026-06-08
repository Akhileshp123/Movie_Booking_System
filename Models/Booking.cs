namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class Booking: BaseEntity
{
    public string CustomerName{get; set;}="";
    public string SeatCategory { get; set; } = "";
    public List<string> SelectedSeats { get; set; } = new();
    public int TicketCount {get; set;}
    public decimal Amount{get; set;}=0.00m;

    public Show Show{get; set;}

    public Booking(int id, string customerName, Show show, string seatCategory, List<string> selectedSeats, decimal amount)
    {
        Id = id;
        CustomerName = customerName;
        Show = show;
        SeatCategory = seatCategory;
        SelectedSeats = selectedSeats;
        TicketCount = selectedSeats.Count;
        Amount = amount;
    }
}