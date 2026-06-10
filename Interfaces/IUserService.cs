namespace MOVIETICKETBOOKINGSYSTEM.Interfaces;

using MOVIETICKETBOOKINGSYSTEM.Models;

public interface IUserService
{
    bool RegisterUser(string username, string password, string email, string phoneNumber, decimal upiBalance, decimal cardBalance, string walletPin);
    bool Login(string username, string password);
    bool UserExists(string username);
    User? GetUser(string username);
    bool SetWalletPin(string username, string walletPin);
    bool VerifyWalletPin(string username, string walletPin);
    void SaveUsers();
}
