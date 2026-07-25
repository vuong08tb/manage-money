using WebApplication1.DTOs.Transaction;

namespace WebApplication1.Repository
{
    public interface ITransactionRepository
    {
        Task<List<TransactionDto>> GetAllAsync();
        Task<TransactionDto?> GetByIdAsync(int id);
        Task<TransactionDto> CreateAsync(CreateTransactionDto dto);
        Task<TransactionDto?> UpdateAsync(int id, UpdateTransactionDto updateTransactionDto);
        Task<TransactionDto?> DeleteAsync(int id);
    }
}
