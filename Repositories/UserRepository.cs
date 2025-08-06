using OnlineBankingFinal.DTOs;
using OnlineBankingFinal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; // For PasswordHasher
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;  // Using PasswordHasher for password handling

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>(); // Instantiate PasswordHasher
        }

        // Add a new user to the database
        public async Task<bool> AddUserAsync(UserDTO userDTO)
        {
            // Validate that the password and confirm password match
            if (userDTO.Password != userDTO.ConfirmPassword)
            {
                return false; // Passwords do not match
            }

            // Check if the email already exists in the database
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.EmailID == userDTO.EmailID);

            if (existingUser != null)
            {
                return false; // Email already exists
            }

            // Hash the password before saving it
            string hashedPassword = HashPassword(userDTO.Password);

            // Map UserDTO to User entity
            var user = new User
            {
                Title = userDTO.Title,
                FullName = userDTO.FullName,
                MobileNumber = userDTO.MobileNumber,
                EmailID = userDTO.EmailID,
                AadharCardNumber = userDTO.AadharCardNumber,
                DateOfBirth = userDTO.DateOfBirth,
                Address = userDTO.Address,
                OccupationType = userDTO.OccupationType,
                SourceOfIncome = userDTO.SourceOfIncome,
                GrossAnnualIncome = userDTO.GrossAnnualIncome,
                Password = hashedPassword // Store the hashed password
            };

            // Add the user to the database
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true; // User registered successfully
        }

        // Get a user by their email address
        public async Task<UserDTO> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.EmailID == email);

            if (user == null)
                return null;

            // Map User entity to UserDTO
            return new UserDTO
            {
                UserID = user.UserID,
                Title = user.Title,
                FullName = user.FullName,
                MobileNumber = user.MobileNumber,
                EmailID = user.EmailID,
                AadharCardNumber = user.AadharCardNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                OccupationType = user.OccupationType,
                SourceOfIncome = user.SourceOfIncome,
                GrossAnnualIncome = user.GrossAnnualIncome
            };
        }

        // Get a user by their UserID
        public async Task<UserDTO> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
                return null;

            // Map User entity to UserDTO
            return new UserDTO
            {
                UserID = user.UserID,
                Title = user.Title,
                FullName = user.FullName,
                MobileNumber = user.MobileNumber,
                EmailID = user.EmailID,
                AadharCardNumber = user.AadharCardNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                OccupationType = user.OccupationType,
                SourceOfIncome = user.SourceOfIncome,
                GrossAnnualIncome = user.GrossAnnualIncome
            };
        }

        // Get a user by their Mobile Number
        public async Task<UserDTO> GetUserByMobileAsync(string mobileNumber)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);

            if (user == null)
                return null;

            // Map User entity to UserDTO
            return new UserDTO
            {
                UserID = user.UserID,
                Title = user.Title,
                FullName = user.FullName,
                MobileNumber = user.MobileNumber,
                EmailID = user.EmailID,
                AadharCardNumber = user.AadharCardNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                OccupationType = user.OccupationType,
                SourceOfIncome = user.SourceOfIncome,
                GrossAnnualIncome = user.GrossAnnualIncome
            };
        }

        // Hash password using PasswordHasher
        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null, password); // Hash the password with PasswordHasher
        }

        // Verify the entered password against the hashed password in the database
        public bool VerifyPassword(string hashedPassword, string enteredPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(null, hashedPassword, enteredPassword);
            return result == PasswordVerificationResult.Success; // Return true if passwords match
        }

        // Update user information in the database
        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        // Implement missing methods

        // Add a user directly from User object
        public async Task AddUserAsync(User user)
        {
            // Add the user to the database
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        // Get a user by their UserID (Interface Implementation)
        Task<User> IUserRepository.GetUserByIdAsync(int userId)
        {
            // Fetch the user by their UserID
            return _context.Users.FirstOrDefaultAsync(u => u.UserID == userId);
        }

        // Get a user by their EmailID (Interface Implementation)
        Task<User> IUserRepository.GetUserByEmailAsync(string email)
        {
            // Fetch the user by their email
            return _context.Users.FirstOrDefaultAsync(u => u.EmailID == email);
        }

        // Get a user by their Mobile Number (Interface Implementation)
        Task<User> IUserRepository.GetUserByMobileAsync(string mobileNumber)
        {
            // Fetch the user by their mobile number
            return _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);
        }
    }
}
