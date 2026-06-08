using System.Diagnostics;
using System.IO;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class FileService
{
    private readonly string _filePath;

    public FileService()
    {
        Directory.CreateDirectory("Bookings");

        _filePath = Path.Combine("Bookings", "booking.txt");
    }

    public void SaveBooking(string bookingrecord)
    {
        File.AppendAllText(_filePath, bookingrecord + Environment.NewLine);

    }

    public void DisplayBookingHistory()
    {
        if (File.Exists(_filePath))
        {
            Console.WriteLine("\nBooking History");

            string content = File.ReadAllText(_filePath);

            Console.WriteLine(content);
        }
        else
        {
            Console.WriteLine("No Booking History Found");
        }
    }

    public void DisplayBookingHistoryForUser(string username)
    {
        if (!File.Exists(_filePath))
        {
            Console.WriteLine("No Booking History Found");
            return;
        }

        var lines = File.ReadAllLines(_filePath);
        var userLines = lines.Where(line => line.Contains($"Customer : {username} |")).ToList();

        Console.WriteLine($"\nBooking History for {username}");
        if (!userLines.Any())
        {
            Console.WriteLine("No bookings found for your account.");
            return;
        }

        var upcoming = new List<string>();
        var active = new List<string>();
        var past = new List<string>();
        DateTime now = DateTime.Now;

        foreach (var line in userLines)
        {
            var showTime = ParseShowTime(line);
            int duration = ParseDuration(line);
            if (showTime is null)
            {
                past.Add(line);
                continue;
            }

            if (now < showTime.Value)
            {
                upcoming.Add(line);
            }
            else if (now <= showTime.Value.AddMinutes(duration))
            {
                active.Add(line);
            }
            else
            {
                past.Add(line);
            }
        }

        if (active.Any())
        {
            Console.WriteLine("\nActive / Booked Bookings:");
            foreach (var bookingLine in active.OrderBy(line => ParseShowTime(line)))
            {
                Console.WriteLine(FormatBookingLineWithStatus(bookingLine));
            }
        }

        if (upcoming.Any())
        {
            Console.WriteLine("\nUpcoming Bookings:");
            foreach (var bookingLine in upcoming.OrderBy(line => ParseShowTime(line)))
            {
                Console.WriteLine(FormatBookingLineWithStatus(bookingLine));
            }
        }

        if (!active.Any() && !upcoming.Any())
        {
            Console.WriteLine("\nNo upcoming or active bookings found.");
        }

        Console.WriteLine("\nAll Booking History:");
        foreach (var line in userLines.OrderBy(line => ParseShowTime(line)))
        {
            Console.WriteLine(FormatBookingLineWithStatus(line));
        }
    }

    private string FormatBookingLineWithStatus(string bookingLine)
    {
        DateTime? showTime = ParseShowTime(bookingLine);
        int duration = ParseDuration(bookingLine);
        if (showTime is null)
        {
            return bookingLine;
        }

        DateTime now = DateTime.Now;
        string status;
        if (now < showTime.Value)
        {
            status = "Upcoming";
        }
        else if (now <= showTime.Value.AddMinutes(duration))
        {
            status = "Booked / In Progress";
        }
        else
        {
            status = "Completed";
        }

        return bookingLine + $" | Status : {status}";
    }

    private int ParseDuration(string bookingLine)
    {
        const string marker = "Duration : ";
        int startIndex = bookingLine.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (startIndex < 0)
        {
            return 0;
        }

        startIndex += marker.Length;
        int endIndex = bookingLine.IndexOf(" |", startIndex, StringComparison.Ordinal);
        if (endIndex < 0)
        {
            endIndex = bookingLine.Length;
        }

        string durationText = bookingLine[startIndex..endIndex].Trim();
        return int.TryParse(durationText, out int duration) ? duration : 0;
    }

    private DateTime? ParseShowTime(string bookingLine)
    {
        const string marker = "Show Time : ";
        int startIndex = bookingLine.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (startIndex < 0)
        {
            return null;
        }

        startIndex += marker.Length;
        int endIndex = bookingLine.IndexOf(" |", startIndex, StringComparison.Ordinal);
        if (endIndex < 0)
        {
            endIndex = bookingLine.Length;
        }

        string showTimeText = bookingLine[startIndex..endIndex].Trim();
        if (DateTime.TryParse(showTimeText, out DateTime showTime))
        {
            return showTime;
        }

        return null;
    }


}