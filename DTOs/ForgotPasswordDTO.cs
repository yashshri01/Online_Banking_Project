namespace OnlineBankingFinal.DTOs{
public class ForgotPasswordDTO
{
    public string UserID { get; set; }  // UserID, if necessary
    public string EmailID { get; set; }  // Add EmailID to identify the user for password reset
}
}
