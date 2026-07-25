namespace WebApplication1.DTOs.Transaction
{
    public class CreateTransactionDto
    {
        public decimal Amount { get; set; }

        public string Description{ get; set; }  = string.Empty;

        public DateTime TransactionDate{ get; set; }

        public int UserId { get; set; }

        public int CategoryId { get; set; }
    }
}
