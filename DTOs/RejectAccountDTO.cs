namespace OnlineBankingFinal.DTOs
{
public class RejectAccountDTO
{
    public int AccountNumber { get; set; }
    public string ReasonForRejection { get; set; }  // Optional: Reason for rejecting the account request
}
}
