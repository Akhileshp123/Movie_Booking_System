using System.Text;
using MOVIETICKETBOOKINGSYSTEM.Exceptions;
using MOVIETICKETBOOKINGSYSTEM.Interfaces;
using MOVIETICKETBOOKINGSYSTEM.Models;
using MOVIETICKETBOOKINGSYSTEM.Services;

namespace MOVIETICKETBOOKINGSYSTEM;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Program Started");
        try
        {
            IUserService userService = new UserService();
            MovieService movieService = new MovieService();
            TheaterService theaterService = new TheaterService();
            ShowService showService = new ShowService(movieService, theaterService);
            ShowTimeService showTimeService = new ShowTimeService();
            SeatService seatService = new SeatService();
            FileService fileService = new FileService();

            while (true)
            {
                User? currentUser = AuthenticateUser(userService);
                if (currentUser is null)
                {
                    Console.WriteLine("Authentication canceled. Application will exit.");
                    return;
                }

                User signedInUser = currentUser;

                while (true)
                {
                    DisplayMainMenu();
                    string? menuChoice = Console.ReadLine();

                    if (menuChoice == "1")
                    {
                        BookTicketFlow(userService, signedInUser, movieService, showService, showTimeService, seatService, fileService);
                    }
                    else if (menuChoice == "2")
                    {
                        fileService.DisplayBookingHistoryForUser(signedInUser.Username);
                    }
                    else if (menuChoice == "3")
                    {
                        ManageWalletBalance(userService, signedInUser);
                    }
                    else if (menuChoice == "4")
                    {
                        TopUpBalances(userService, signedInUser);
                    }
                    else if (menuChoice == "5")
                    {
                        Console.WriteLine("Logging out...");
                        break;
                    }
                    else if (menuChoice == "6")
                    {
                        Console.WriteLine("Exiting application...");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection. Please choose a valid menu option.");
                    }
                }
            }
        }
        catch (BookingException ex)
        {
            Console.WriteLine($"Booking Error : {ex}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"System Error: {ex}");
        }
        finally
        {
            Console.WriteLine("\nApplication Closed");
        }
    }

    private static User? AuthenticateUser(IUserService userService)
    {
        while (true)
        {
            Console.WriteLine("\nPlease select an option:");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                var registeredUser = Register(userService);
                if (registeredUser is not null)
                {
                    Console.WriteLine("Registration successful. You are now logged in.");
                    return registeredUser;
                }
            }
            else if (choice == "2")
            {
                User? user = Login(userService);
                if (user is not null)
                {
                    return user;
                }
            }
            else if (choice == "3")
            {
                return null;
            }
            else
            {
                Console.WriteLine("Invalid selection. Please try again.");
            }
        }
    }

    private static User? Register(IUserService userService)
    {
        Console.Write("\nEnter username: ");
        string? username = Console.ReadLine()?.Trim();
        Console.Write("Enter password: ");
        string? password = ReadPassword();
        Console.Write("Confirm password: ");
        string? confirmPassword = ReadPassword();
        Console.Write("Enter email: ");
        string? email = Console.ReadLine()?.Trim();
        Console.Write("Enter phone number: ");
        string? phoneNumber = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.WriteLine("Username, password, email, and phone number must not be empty.");
            return null;
        }

        if (password != confirmPassword)
        {
            Console.WriteLine("Passwords do not match.");
            return null;
        }

        if (userService.UserExists(username))
        {
            Console.WriteLine("Username already exists.");
            return null;
        }

        decimal upiBalance = GetDecimalInput("Enter initial UPI balance (or 0): ");
        decimal cardBalance = GetDecimalInput("Enter initial card balance (or 0): ");

        Console.Write("Create a 4-digit wallet PIN: ");
        string walletPin = ReadPin();
        Console.Write("Confirm wallet PIN: ");
        string confirmWalletPin = ReadPin();

        if (walletPin != confirmWalletPin)
        {
            Console.WriteLine("Wallet PINs do not match.");
            return null;
        }

        if (!userService.RegisterUser(username, password, email, phoneNumber, upiBalance, cardBalance, walletPin))
        {
            Console.WriteLine("Registration failed. Please try again.");
            return null;
        }

        return userService.GetUser(username);
    }

    private static User? Login(IUserService userService)
    {
        Console.Write("\nEnter username: ");
        string? username = Console.ReadLine()?.Trim();
        Console.Write("Enter password: ");
        string? password = ReadPassword();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Username and password must not be empty.");
            return null;
        }

        if (userService.Login(username, password))
        {
            var user = userService.GetUser(username);
            if (user is not null)
            {
                Console.WriteLine($"Login successful. Welcome, {user.Username}!");
                Console.WriteLine($"Current UPI balance: ₹{user.UpiBalance} | Card balance: ₹{user.CardBalance}");
                return user;
            }
        }

        Console.WriteLine("Login failed. Username or password is incorrect.");
        return null;
    }

    private static string ReadPassword()
    {
        StringBuilder builder = new();
        ConsoleKeyInfo key;

        while (true)
        {
            key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace && builder.Length > 0)
            {
                builder.Length--;
                Console.Write("\b \b");
                continue;
            }

            builder.Append(key.KeyChar);
            Console.Write('*');
        }

        return builder.ToString();
    }

    private static decimal GetDecimalInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a valid non-negative amount.");
        }
    }

    private static void TopUpBalances(IUserService userService, User currentUser)
    {
        while (true)
        {
            Console.WriteLine($"\nCurrent balances: UPI ₹{currentUser.UpiBalance}, Card ₹{currentUser.CardBalance}");
            Console.WriteLine("Do you want to add money to your balance?");
            Console.WriteLine("1. Add to UPI balance");
            Console.WriteLine("2. Add to Card balance");
            Console.WriteLine("3. Continue without adding");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                decimal amount = GetDecimalInput("Enter amount to add to UPI balance: ");
                currentUser.UpiBalance += amount;
                userService.SaveUsers();
                Console.WriteLine($"UPI balance updated. New balance: ₹{currentUser.UpiBalance}");
            }
            else if (choice == "2")
            {
                decimal amount = GetDecimalInput("Enter amount to add to Card balance: ");
                currentUser.CardBalance += amount;
                userService.SaveUsers();
                Console.WriteLine($"Card balance updated. New balance: ₹{currentUser.CardBalance}");
            }
            else if (choice == "3")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid selection. Please try again.");
            }
        }
    }

    private static void ManageWalletBalance(IUserService userService, User currentUser)
    {
        while (true)
        {
            Console.WriteLine($"\nWallet Balances:");
            Console.WriteLine($"  In-App Wallet: ₹{currentUser.WalletBalance}");
            Console.WriteLine($"  UPI Balance: ₹{currentUser.UpiBalance}");
            Console.WriteLine($"  Card Balance: ₹{currentUser.CardBalance}");
            Console.WriteLine($"  Wallet PIN: {(currentUser.HasWalletPin ? "Set" : "Not Set")}");
            Console.WriteLine("\n1. Create or reset wallet PIN");
            Console.WriteLine("2. Add money to wallet from UPI");
            Console.WriteLine("3. Add money to wallet from Card");
            Console.WriteLine("4. Return to main menu");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateWalletPinForUser(userService, currentUser);
            }
            else if (choice == "2")
            {
                TransferToWallet(userService, currentUser, "UPI");
            }
            else if (choice == "3")
            {
                TransferToWallet(userService, currentUser, "Card");
            }
            else if (choice == "4")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid selection. Please choose 1, 2, 3, or 4.");
            }
        }
    }

    private static bool EnsureWalletHasAmount(IUserService userService, User currentUser, decimal amount)
    {
        if (currentUser.WalletBalance >= amount)
        {
            return true;
        }

        Console.WriteLine($"\nYour in-app wallet balance is ₹{currentUser.WalletBalance}, but booking requires ₹{amount}.");
        if (!AskYesNo("Would you like to add money to the wallet from UPI or Card? (y/n): "))
        {
            return false;
        }

        while (currentUser.WalletBalance < amount)
        {
            Console.WriteLine($"Current wallet balance: ₹{currentUser.WalletBalance}");
            Console.WriteLine($"Amount needed: ₹{amount - currentUser.WalletBalance}");
            Console.WriteLine("1. Add from UPI");
            Console.WriteLine("2. Add from Card");
            Console.WriteLine("3. Cancel booking");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                if (!TransferToWallet(userService, currentUser, "UPI"))
                {
                    return false;
                }
            }
            else if (choice == "2")
            {
                if (!TransferToWallet(userService, currentUser, "Card"))
                {
                    return false;
                }
            }
            else if (choice == "3")
            {
                return false;
            }
            else
            {
                Console.WriteLine("Invalid selection. Please choose 1, 2, or 3.");
            }

            if (currentUser.WalletBalance >= amount)
            {
                return true;
            }

            if (!AskYesNo("Wallet is still insufficient. Add more money? (y/n): "))
            {
                return false;
            }
        }

        return currentUser.WalletBalance >= amount;
    }

    private static bool TransferToWallet(IUserService userService, User currentUser, string source)
    {
        decimal sourceBalance = source == "UPI" ? currentUser.UpiBalance : currentUser.CardBalance;
        if (sourceBalance <= 0)
        {
            Console.WriteLine($"No funds available in {source} to transfer.");
            return false;
        }

        decimal amount = GetDecimalInput($"Enter amount to transfer from {source} to in-app wallet: ");
        if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be greater than zero.");
            return false;
        }

        if (amount > sourceBalance)
        {
            Console.WriteLine($"Insufficient {source} balance. Available: ₹{sourceBalance}.");
            return false;
        }

        if (source == "UPI")
        {
            currentUser.UpiBalance -= amount;
        }
        else
        {
            currentUser.CardBalance -= amount;
        }

        currentUser.WalletBalance += amount;
        userService.SaveUsers();

        Console.WriteLine($"Transferred ₹{amount} from {source} to in-app wallet.");
        Console.WriteLine($"New wallet balance: ₹{currentUser.WalletBalance}");
        return true;
    }

    private static void CreateWalletPinForUser(IUserService userService, User currentUser)
    {
        Console.WriteLine(currentUser.HasWalletPin ? "\nReset your wallet PIN." : "\nCreate a new wallet PIN.");
        Console.Write("Enter new 4-digit wallet PIN: ");
        string walletPin = ReadPin();
        Console.Write("Confirm wallet PIN: ");
        string confirmWalletPin = ReadPin();

        if (walletPin != confirmWalletPin)
        {
            Console.WriteLine("Wallet PINs do not match.");
            return;
        }

        if (userService.SetWalletPin(currentUser.Username, walletPin))
        {
            currentUser.WalletPinHash = userService.GetUser(currentUser.Username)?.WalletPinHash ?? currentUser.WalletPinHash;
            Console.WriteLine("Wallet PIN saved successfully.");
        }
        else
        {
            Console.WriteLine("Unable to save wallet PIN. Please try again.");
        }
    }

    private static string ReadPin()
    {
        while (true)
        {
            string pin = ReadPassword();
            if (pin.Length == 4 && pin.All(char.IsDigit))
            {
                return pin;
            }

            Console.WriteLine("PIN must be exactly 4 digits. Please try again.");
            Console.Write("Enter PIN: ");
        }
    }

    private static bool VerifyWalletPin(IUserService userService, User currentUser)
    {
        const int maxAttempts = 3;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            Console.Write("Enter wallet PIN: ");
            string pin = ReadPin();
            if (userService.VerifyWalletPin(currentUser.Username, pin))
            {
                return true;
            }
            Console.WriteLine($"Invalid PIN. {maxAttempts - attempt} attempt(s) remaining.");
        }

        return false;
    }

    private static void DisplayMainMenu()
    {
        Console.WriteLine("\nMAIN MENU");
        Console.WriteLine("========================================");
        Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Book Ticket");
        Console.WriteLine("2. View My Tickets");
        Console.WriteLine("3. View Wallet Balances");
        Console.WriteLine("4. Add Balance");
        Console.WriteLine("5. Logout");
        Console.WriteLine("6. Exit");
        Console.Write("Choice: ");
    }

    private static void BookTicketFlow(
        IUserService userService,
        User currentUser,
        MovieService movieService,
        ShowService showService,
        ShowTimeService showTimeService,
        SeatService seatService,
        FileService fileService)
    {
        Movie? selectedMovie = SelectMovie(movieService);
        if (selectedMovie is null)
        {
            Console.WriteLine("No movie selected. Returning to main menu.");
            return;
        }

        Theater? selectedTheater = SelectTheater(showService, selectedMovie);
        if (selectedTheater is null)
        {
            Console.WriteLine("No theater selected. Returning to main menu.");
            return;
        }

        DateTime? selectedShowTime = SelectShowTime(showTimeService, selectedTheater, selectedMovie);
        if (selectedShowTime is null)
        {
            Console.WriteLine("No showtime selected. Returning to main menu.");
            return;
        }

        SeatCategory? selectedCategory = SelectSeatCategory(selectedTheater);
        if (selectedCategory is null)
        {
            Console.WriteLine("No seat category selected. Returning to main menu.");
            return;
        }

        var selectedSeats = SelectSeats(selectedTheater, selectedCategory.Value, seatService, selectedMovie, selectedShowTime.Value);
        if (selectedSeats is null || !selectedSeats.Any())
        {
            Console.WriteLine("No seats selected. Returning to main menu.");
            return;
        }

        int ticketCount = selectedSeats.Count;
        decimal amount = GetSeatPriceForCategory(selectedCategory.Value) * ticketCount;

        string? paymentMethod = SelectPaymentMethod(userService, currentUser, amount);
        if (paymentMethod is null)
        {
            Console.WriteLine("Payment canceled. Returning to main menu.");
            return;
        }

        if (string.IsNullOrWhiteSpace(currentUser.Username))
        {
            throw new BookingException("Invalid Customer");
        }

        if (selectedMovie is null)
        {
            throw new BookingException("Invalid Movie");
        }

        if (selectedShowTime is null)
        {
            throw new BookingException("Invalid Show");
        }

        if (selectedSeats is null || ticketCount <= 0)
        {
            throw new BookingException("Invalid Ticket Count");
        }

        if (paymentMethod == "Wallet" && currentUser.WalletBalance < amount)
        {
            throw new BookingException("Insufficient Balance");
        }

        if (paymentMethod == "UPI" && currentUser.UpiBalance < amount)
        {
            throw new BookingException("Insufficient Balance");
        }

        if (paymentMethod == "Card" && currentUser.CardBalance < amount)
        {
            throw new BookingException("Insufficient Balance");
        }

        DeductBalance(currentUser, paymentMethod, amount);
        userService.SaveUsers();

        seatService.ReserveSeats(selectedTheater, selectedCategory.Value, selectedMovie, selectedShowTime.Value, selectedSeats);

        Show selectedShow = new Show(1, selectedMovie, selectedTheater, selectedShowTime.Value);
        Booking booking = new Booking(101, currentUser.Username, selectedShow, selectedCategory.Value.ToString(), selectedSeats, amount);

        IPaymentService paymentService = paymentMethod == "Card" ? new CardPaymentService() : paymentMethod == "UPI" ? new UpiPaymentService() : new WalletPaymentService();
        INotificationService notificationService = new EmailNotificationService();
        BookingService bookingService = new BookingService(paymentService, notificationService, fileService);

        bookingService.BookTicket(booking);
    }

    private static string? SelectPaymentMethod(IUserService userService, User currentUser, decimal amount)
    {
        while (true)
        {
            Console.WriteLine($"\nBooking amount: ₹{amount}");
            Console.WriteLine($"Wallet: ₹{currentUser.WalletBalance} | UPI: ₹{currentUser.UpiBalance} | Card: ₹{currentUser.CardBalance}");
            Console.WriteLine("Select payment method:");
            Console.WriteLine("1. Wallet");
            Console.WriteLine("2. UPI");
            Console.WriteLine("3. Card");
            Console.WriteLine("4. Check balances");
            Console.WriteLine("5. Cancel booking");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                if (!currentUser.HasWalletPin)
                {
                    Console.WriteLine("No wallet PIN set. Please create one from the wallet menu before using wallet payment.");
                    return null;
                }

                if (currentUser.WalletBalance >= amount)
                {
                    if (VerifyWalletPin(userService, currentUser))
                    {
                        return "Wallet";
                    }

                    Console.WriteLine("Wallet payment denied. Invalid PIN.");
                    continue;
                }

                Console.WriteLine("Insufficient wallet balance.");
                if (AskYesNo("Would you like to top up your wallet now? (y/n): "))
                {
                    ManageWalletBalance(userService, currentUser);
                }
            }
            else if (choice == "2")
            {
                if (currentUser.UpiBalance >= amount)
                {
                    return "UPI";
                }

                Console.WriteLine("Insufficient UPI balance.");
                if (AskYesNo("Would you like to add money to UPI? (y/n): "))
                {
                    decimal topUp = GetDecimalInput("Enter amount to add to UPI balance: ");
                    currentUser.UpiBalance += topUp;
                }
            }
            else if (choice == "3")
            {
                if (currentUser.CardBalance >= amount)
                {
                    return "Card";
                }

                Console.WriteLine("Insufficient card balance.");
                if (AskYesNo("Would you like to add money to Card? (y/n): "))
                {
                    decimal topUp = GetDecimalInput("Enter amount to add to Card balance: ");
                    currentUser.CardBalance += topUp;
                }
            }
            else if (choice == "4")
            {
                Console.WriteLine($"\nCurrent balances: Wallet ₹{currentUser.WalletBalance}, UPI ₹{currentUser.UpiBalance}, Card ₹{currentUser.CardBalance}");
            }
            else if (choice == "5")
            {
                return null;
            }
            else
            {
                Console.WriteLine("Invalid selection. Please try again.");
            }
        }
    }

    private static bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input == "y" || input == "yes")
            {
                return true;
            }
            if (input == "n" || input == "no")
            {
                return false;
            }

            Console.WriteLine("Please answer y or n.");
        }
    }

    private static void DeductBalance(User currentUser, string paymentMethod, decimal amount)
    {
        if (paymentMethod == "UPI")
        {
            currentUser.UpiBalance -= amount;
            Console.WriteLine($"₹{amount} deducted from UPI balance. Remaining UPI balance: ₹{currentUser.UpiBalance}");
        }
        else if (paymentMethod == "Card")
        {
            currentUser.CardBalance -= amount;
            Console.WriteLine($"₹{amount} deducted from Card balance. Remaining Card balance: ₹{currentUser.CardBalance}");
        }
        else if (paymentMethod == "Wallet")
        {
            currentUser.WalletBalance -= amount;
            Console.WriteLine($"₹{amount} deducted from Wallet balance. Remaining Wallet balance: ₹{currentUser.WalletBalance}");
        }
    }

    private static Movie? SelectMovie(MovieService movieService)
    {
        var movies = movieService.GetAllMovies();

        if (!movies.Any())
        {
            Console.WriteLine("No movies are currently available.");
            return null;
        }

        while (true)
        {
            Console.WriteLine("\nAvailable movies:");
            foreach (var movie in movies)
            {
                Console.WriteLine($"{movie.Id}. {movie.Title} ({movie.Language}) - {movie.Duration} min");
            }

            Console.Write("Enter the movie ID to book or 0 to exit: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int movieId))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (movieId == 0)
            {
                return null;
            }

            var selectedMovie = movieService.GetMovieById(movieId);
            if (selectedMovie is null)
            {
                Console.WriteLine("Movie not found. Please choose a valid movie ID.");
                continue;
            }

            return selectedMovie;
        }
    }

    private static Theater? SelectTheater(ShowService showService, Movie selectedMovie)
    {
        var theaters = showService.GetTheatersForMovie(selectedMovie.Id);
        if (!theaters.Any())
        {
            Console.WriteLine($"No theaters are showing {selectedMovie.Title}.");
            return null;
        }

        while (true)
        {
            Console.WriteLine($"\nAvailable theaters for {selectedMovie.Title}:");
            foreach (var theater in theaters)
            {
                Console.WriteLine($"{theater.Id}. {theater.Name} ({theater.Location})");
            }

            Console.Write("Enter the theater ID to select or 0 to exit: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int theaterId))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (theaterId == 0)
            {
                return null;
            }

            var selectedTheater = theaters.FirstOrDefault(t => t.Id == theaterId);
            if (selectedTheater is null)
            {
                Console.WriteLine("Theater not found. Please choose a valid theater ID.");
                continue;
            }

            return selectedTheater;
        }
    }

    private static DateTime? SelectShowTime(ShowTimeService showTimeService, Theater selectedTheater, Movie selectedMovie)
    {
        var showTimes = showTimeService.GetShowTimes(selectedTheater.Id, selectedMovie.Duration)
            .Where(t => t >= DateTime.Now)
            .ToList();
        if (!showTimes.Any())
        {
            Console.WriteLine("No upcoming showtimes available for the selected theater.");
            return null;
        }

        while (true)
        {
            Console.WriteLine($"\nAvailable showtimes for {selectedMovie.Title} at {selectedTheater.Name}:");
            for (int i = 0; i < showTimes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {showTimes[i]:dd-MM-yyyy HH:mm}");
            }

            Console.Write("Enter the showtime number to select or 0 to exit: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int selection))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (selection == 0)
            {
                return null;
            }

            if (selection < 1 || selection > showTimes.Count)
            {
                Console.WriteLine("Please choose a valid showtime number.");
                continue;
            }

            return showTimes[selection - 1];
        }
    }

    private static SeatCategory? SelectSeatCategory(Theater theater)
    {
        var availableCategories = GetAvailableSeatCategoriesForTheater(theater);
        if (!availableCategories.Any())
        {
            Console.WriteLine("No seat categories are available for this theater.");
            return null;
        }

        while (true)
        {
            Console.WriteLine("\nDisplay Seat Categories");
            foreach (var category in availableCategories)
            {
                Console.WriteLine($"{(int)category}. {category}");
            }

            Console.WriteLine("0. Cancel booking");
            Console.Write("Select category: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (choice == 0)
            {
                return null;
            }

            if (Enum.IsDefined(typeof(SeatCategory), choice))
            {
                var category = (SeatCategory)choice;
                if (!availableCategories.Contains(category))
                {
                    Console.WriteLine("This category is not available at the selected theater. Please choose another.");
                    continue;
                }

                Console.WriteLine($"\nSelected category: {category}");
                DisplaySeatStructure(theater);
                return category;
            }

            Console.WriteLine("Invalid category selection. Please try again.");
        }
    }

    private static List<string>? SelectSeats(Theater theater, SeatCategory category, SeatService seatService, Movie movie, DateTime showTime)
    {
        while (true)
        {
            var seatStatuses = seatService.GetSeatStatusForCategory(theater, category, movie, showTime);
            Console.WriteLine($"\nDisplay seat status for {category}:");
            foreach (var seat in seatStatuses)
            {
                Console.WriteLine($"{seat.Key} {(seat.Value ? "Available" : "Booked")}");
            }

            Console.WriteLine("\nSelect seat numbers separated by commas or spaces (example: R1,R3,R4) or 0 to cancel:");
            Console.Write("Selection: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please enter at least one seat.");
                continue;
            }

            if (input.Trim() == "0")
            {
                return null;
            }

            var requestedSeats = input
                .Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(seat => seat.Trim().ToUpperInvariant())
                .Distinct()
                .ToList();

            if (!requestedSeats.Any())
            {
                Console.WriteLine("Please enter at least one seat.");
                continue;
            }

            var invalidSeats = requestedSeats.Where(seat => !seatStatuses.ContainsKey(seat)).ToList();
            if (invalidSeats.Any())
            {
                Console.WriteLine($"Invalid seat selection: {string.Join(", ", invalidSeats)}. Please select valid seats from the category.");
                continue;
            }

            var bookedSeats = requestedSeats.Where(seat => !seatStatuses[seat]).ToList();
            if (bookedSeats.Any())
            {
                Console.WriteLine($"These seats are already booked: {string.Join(", ", bookedSeats)}.");
                Console.WriteLine("Please choose other seats.");
                continue;
            }

            return requestedSeats;
        }
    }

    private static void DisplaySeatStructure(Theater theater)
    {
        Console.WriteLine("\nSEAT STRUCTURE");

        foreach (var category in GetAvailableSeatCategoriesForTheater(theater))
        {
            Console.WriteLine($"\n{category}");
            foreach (var seat in GetSeatCodesForCategory(theater, category))
            {
                Console.WriteLine(seat);
            }
        }
    }

    private static IReadOnlyList<SeatCategory> GetAvailableSeatCategoriesForTheater(Theater theater)
    {
        return GetTheaterSeatLayout(theater).Keys.ToList().AsReadOnly();
    }

    private static IReadOnlyDictionary<SeatCategory, string[]> GetTheaterSeatLayout(Theater theater)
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

    private static string[] GetSeatCodesForCategory(Theater theater, SeatCategory category)
    {
        var layout = GetTheaterSeatLayout(theater);
        return layout.TryGetValue(category, out var seats) ? seats : Array.Empty<string>();
    }

    private static decimal GetSeatPriceForCategory(SeatCategory category)
    {
        return category switch
        {
            SeatCategory.Recliner => 400m,
            SeatCategory.Exclusive => 250m,
            SeatCategory.Classic => 150m,
            _ => 0m,
        };
    }

    private static int SelectTicketCount(int maxTickets)
    {
        while (true)
        {
            Console.Write($"Enter the number of tickets you want to book (1-{maxTickets}): ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int ticketCount) || ticketCount <= 0 || ticketCount > maxTickets)
            {
                Console.WriteLine($"Please enter a valid ticket count between 1 and {maxTickets}.");
                continue;
            }

            return ticketCount;
        }
    }
}