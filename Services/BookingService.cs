using MOVIETICKETBOOKINGSYSTEM.Exceptions;
using MOVIETICKETBOOKINGSYSTEM.Interfaces;
using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class BookingService
{
    private readonly IPaymentService _paymentService;
    private readonly INotificationService _notificationsService;

    private readonly FileService _fileService;

    public BookingService(IPaymentService paymentService, INotificationService notificationsService, FileService fileService)
    {
        _paymentService = paymentService;
        _notificationsService = notificationsService;
        _fileService = fileService;
    }

    public void BookTicket(Booking booking)
    {
        if (booking is null)
        {
            throw new BookingException("Invalid booking request");
        }

        if (string.IsNullOrWhiteSpace(booking.CustomerName))
        {
            throw new BookingException("Invalid Customer");
        }

        if (booking.Show is null || booking.Show.Theater is null)
        {
            throw new BookingException("Invalid Show");
        }

        if (booking.Show.Movie is null || string.IsNullOrWhiteSpace(booking.Show.Movie.Title))
        {
            throw new BookingException("Invalid Movie");
        }

        if (booking.Show.ShowTime == default)
        {
            throw new BookingException("Invalid Show");
        }

        if (booking.SelectedSeats is null || booking.TicketCount <= 0 || booking.SelectedSeats.Count != booking.TicketCount)
        {
            throw new BookingException("Invalid Ticket Count");
        }

        if (booking.Amount <= 0)
        {
            throw new BookingException("Amount Must Be Greater Than Zero");
        }

        _paymentService.ProcessPayment(booking.Amount);
        _notificationsService.SendNotification("Booking Successful");

        string bookingRecord =
        $"Customer : {booking.CustomerName} | " +
        $"Movie : {booking.Show.Movie.Title} | " +
        $"Theater : {booking.Show.Theater.Name} | " +
        $"Show Time : {booking.Show.ShowTime:O} | " +
        $"Duration : {booking.Show.Movie.Duration} | " +
        $"Seat Category : {booking.SeatCategory} | " +
        $"Seats : {string.Join(",", booking.SelectedSeats)} | " +
        $"Tickets : {booking.TicketCount} | " +
        $"Amount : {booking.Amount}";


        _fileService.SaveBooking(bookingRecord);

        Console.WriteLine("\nBooking Completed Successfully");

    }



}