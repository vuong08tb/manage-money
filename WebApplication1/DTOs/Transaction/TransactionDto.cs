namespace WebApplication1.DTOs.Transaction
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        // ngay tao
        public string UserName { get; set; }= string.Empty;

        public string CategoryName { get; set; }= string.Empty;

    }
}
