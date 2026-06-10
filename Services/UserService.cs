using System.Security.Cryptography;
using System.Text;
using MOVIETICKETBOOKINGSYSTEM.Interfaces;
using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class UserService : IUserService
{
    private readonly string _userFilePath;
    private readonly List<User> _users = new();

    public UserService()
    {
        Directory.CreateDirectory("Users");
        _userFilePath = Path.Combine("Users", "users.txt");
        LoadUsers();
    }

    public bool RegisterUser(string username, string password, string email, string phoneNumber, decimal upiBalance, decimal cardBalance, string walletPin)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(walletPin))
        {
            return false;
        }

        username = username.Trim();

        if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        string passwordHash = ComputeHash(password);
        string walletPinHash = ComputeHash(walletPin);
        int newId = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
        var user = new User(newId, username, passwordHash, email.Trim(), phoneNumber.Trim(), upiBalance, cardBalance, 0m, walletPinHash, DateTime.UtcNow);

        _users.Add(user);
        SaveUsers();

        return true;
    }

    public bool Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        var user = _users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
        return user is not null && VerifyHash(password, user.PasswordHash);
    }

    public bool UserExists(string username)
        => _users.Any(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool SetWalletPin(string username, string walletPin)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(walletPin))
        {
            return false;
        }

        var user = GetUser(username);
        if (user is null)
        {
            return false;
        }

        user.WalletPinHash = ComputeHash(walletPin);
        SaveUsers();
        return true;
    }

    public bool VerifyWalletPin(string username, string walletPin)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(walletPin))
        {
            return false;
        }

        var user = GetUser(username);
        return user is not null && VerifyHash(walletPin, user.WalletPinHash);
    }

    public User? GetUser(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        return _users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public void SaveUsers()
    {
        File.WriteAllLines(_userFilePath, _users.Select(u => $"{u.Id}|{u.Username}|{u.PasswordHash}|{u.Email}|{u.PhoneNumber}|{u.UpiBalance}|{u.CardBalance}|{u.WalletBalance}|{u.WalletPinHash}|{u.RegisteredAt:O}"));
    }

    private void LoadUsers()
    {
        if (!File.Exists(_userFilePath))
        {
            return;
        }

        foreach (var line in File.ReadAllLines(_userFilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 8)
            {
                continue;
            }

            if (!int.TryParse(parts[0], out int id) ||
                !decimal.TryParse(parts[5], out decimal upiBalance) ||
                !decimal.TryParse(parts[6], out decimal cardBalance) ||
                !decimal.TryParse(parts[7], out decimal walletBalance) ||
                !DateTime.TryParse(parts[^1], out DateTime registeredAt))
            {
                continue;
            }

            string walletPinHash = parts.Length >= 9 ? parts[8] : string.Empty;

            _users.Add(new User(id, parts[1], parts[2], parts[3], parts[4], upiBalance, cardBalance, walletBalance, walletPinHash, registeredAt));
        }
    }

    private static string ComputeHash(string text)
    {
        using var sha = SHA256.Create();
        byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifyHash(string text, string hash)
    {
        return ComputeHash(text) == hash;
    }
}
