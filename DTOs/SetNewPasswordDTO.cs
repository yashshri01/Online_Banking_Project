namespace OnlineBankingFinal.DTOs
{
public class SetNewPasswordDTO

{
    public string UserID { get; set; }
    public string NewPassword { get; set; }
    public string EmailID { get; set; }  // Add EmailID to identify the user
}
}
