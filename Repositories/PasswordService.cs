public class PasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        using (var hmac = new System.Security.Cryptography.HMACSHA512())
        {
            var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash); // return hashed password as base64
        }
    }

    public bool VerifyPassword(string hashedPassword, string enteredPassword)
    {
        // Verify hashed password
        return hashedPassword == HashPassword(enteredPassword);
    }
}