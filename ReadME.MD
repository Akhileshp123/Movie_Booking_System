# Movie Ticket Booking System

## Overview

This is a console-based movie ticket booking system implemented in C# (.NET 10.0). It demonstrates core object-oriented design principles plus a simple data-driven booking flow.

## Current Features

- User registration and login with email, phone number, and initial payment balances
- Movie selection from a file (`Movies/movie.txt`)
- Theater selection based on available shows for the chosen movie
- Automatic showtime generation using movie duration and a minimum 10-minute gap
- Booking creation and validation
- Payment processing via `IPaymentService` implementations
- Notification sending via `INotificationService`
- Booking history persistence to `Bookings/booking.txt`

## Files and Data Sources

- `ReadME.MD` - project documentation
- `ProjectConcepts.txt` - concept summary and flow description
- `Movies/movie.txt` - available movies list
- `Theaters/theater.txt` - available theaters list
- `Shows/show.txt` - movie to theater show mapping
- `ShowTimes/showtime.txt` - theater base showtime configuration with gaps
- `Users/users.txt` - saved user credentials (hashed passwords)
- `Bookings/booking.txt` - saved booking history

## How the Booking Flow Works

1. The app starts and asks the user to register, login, or exit
2. On login, the app loads available movies from `Movies/movie.txt`
3. The user selects a movie by its ID
4. The system finds theaters that show that movie
5. The user selects a theater from the available options
6. The app generates showtimes for the selected theater using:
   - theater base start time
   - movie duration
   - minimum 10-minute gap between showtimes
7. The user picks a showtime
8. The user enters how many tickets to book
9. The app calculates the total amount and processes payment
10. A booking record is saved to `Bookings/booking.txt`
11. Booking history is displayed

## Running the Project

1. Open the project in Visual Studio or VS Code
2. Ensure the target framework is `.NET 10.0`
3. Run the project with `dotnet run`
4. Follow the console prompts for registration/login, movie selection, theater selection, showtime selection, and booking

## Design Concepts Used

- OOP: classes for `Movie`, `Theater`, `Show`, `Booking`, `User`, services, and exceptions
- Inheritance: entity classes inherit from `BaseEntity`
- Abstraction: interfaces such as `IPaymentService`, `INotificationService`, and `IUserService`
- Polymorphism: multiple payment implementations and notification implementations
- Encapsulation: use of properties and service classes to separate responsibilities
- Dependency Injection: `BookingService` receives required services in its constructor

## Next Improvements

- Add a payment menu for UPI and card options
- Add a notification menu for email and SMS
- Allow multiple bookings in one session
- Add an interactive main menu
- Add filtering by theater location or movie language
