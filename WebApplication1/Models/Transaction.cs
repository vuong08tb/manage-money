namespace WebApplication1.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        // ngay tao
        public DateTime CreateAt { get; set; } = DateTime.Now;
        //khoa ngoai
        public int UserId { get; set; }
        // tham chieu den User
        public User? User { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
