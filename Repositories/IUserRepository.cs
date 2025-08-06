using OnlineBankingFinal.Models;

public interface IUserRepository
{
    Task<User> GetUserByIdAsync(int userId);
    Task<User> GetUserByEmailAsync(string email);
    Task<User> GetUserByMobileAsync(string mobileNumber);
    Task AddUserAsync(User user);
    Task UpdateUserAsync(User user);

    // Hashing and verification methods for passwords
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string enteredPassword);

    
    
}
