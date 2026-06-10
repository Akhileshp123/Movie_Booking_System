namespace MOVIETICKETBOOKINGSYSTEM.Models;

public class User : BaseEntity
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public decimal UpiBalance { get; set; } = 0m;
    public decimal CardBalance { get; set; } = 0m;
    public decimal WalletBalance { get; set; } = 0m;
    public string WalletPinHash { get; set; } = string.Empty;
    public bool HasWalletPin => !string.IsNullOrWhiteSpace(WalletPinHash);
    public DateTime RegisteredAt { get; set; }

    public User(int id, string username, string passwordHash, string email, string phoneNumber, decimal upiBalance, decimal cardBalance, decimal walletBalance, string walletPinHash, DateTime registeredAt)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        PhoneNumber = phoneNumber;
        UpiBalance = upiBalance;
        CardBalance = cardBalance;
        WalletBalance = walletBalance;
        WalletPinHash = walletPinHash;
        RegisteredAt = registeredAt;
    }
}