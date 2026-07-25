using Microsoft.EntityFrameworkCore;
using System.Transactions;
using WebApplication1.Data;
using WebApplication1.DTOs.Transaction;

namespace WebApplication1.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;
        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TransactionDto>> GetAllAsync()
        {
            return await _context.Transactions
                                  .Include(x => x.User)
                                  .Include(x => x.Category)
                                  .Select(x => new TransactionDto
                                  {
                                      Id = x.Id,
                                      Amount = x.Amount,
                                      Description = x.Description,
                                      UserName = x.User!.UserName,
                                      CategoryName = x.Category!.Name
                                  }).ToListAsync();
        }

        public async Task<TransactionDto?> GetByIdAsync(int id)
        {
            return await _context
                .Transactions
                .Include(x => x.User)
                .Include(x => x.Category)
                .Where(x => x.Id == id)
                .Select(x => new TransactionDto
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    Description = x.Description,
                    TransactionDate = x.TransactionDate,
                    UserName = x.User!.UserName,
                    CategoryName = x.Category!.Name
                })
                .FirstOrDefaultAsync();
        }
        public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto)
        {
            var userExists = await _context.Users.AnyAsync(x => x.Id == dto.UserId);
            if (!userExists)
            {
                return null;
            }
            var categoryExists = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId);
            if (!categoryExists)
            {
                return null;
            }
            var transaction = new Models.Transaction
            {
                Amount = dto.Amount,
                Description = dto.Description,
                TransactionDate = dto.TransactionDate,
                UserId = dto.UserId,
                CategoryId = dto.CategoryId
            };
            await _context.Transactions.AddAsync(transaction);

            await _context.SaveChangesAsync();

            var createdTransaction = await _context.Transactions
             .Include(x => x.User)
              .Include(x => x.Category)
             .FirstOrDefaultAsync(x => x.Id == transaction.Id);
            return new TransactionDto
            {
                Id = createdTransaction!.Id,
                Amount = createdTransaction.Amount,
                Description = createdTransaction.Description,
                TransactionDate = createdTransaction.TransactionDate,
                UserName = createdTransaction.User!.UserName,
                CategoryName = createdTransaction.Category!.Name
            };
        }
        public async Task<TransactionDto?> UpdateAsync(int id,UpdateTransactionDto dto)
        {
            var transaction = await _context.Transactions
                .Include(x => x.User)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (transaction == null)
            {
                return null;
            }

            var categoryExists = await _context.Categories
                .AnyAsync(x => x.Id == dto.CategoryId);

            if (!categoryExists)
            {
                return null;
            }

            transaction.Amount = dto.Amount;
            transaction.Description = dto.Description;
            transaction.TransactionDate = dto.TransactionDate;
            transaction.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            await _context.Entry(transaction)
                .Reference(x => x.Category)
                .LoadAsync();

            return new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                UserName = transaction.User!.UserName,
                CategoryName = transaction.Category!.Name
            };
        }
        public async Task<TransactionDto?> DeleteAsync( int id)
        {
            var transaction = await _context.Transactions
                .Include(x => x.User)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (transaction == null)
            {
                return null;
            }

            var result = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                UserName = transaction.User!.UserName,
                CategoryName = transaction.Category!.Name
            };

            _context.Transactions.Remove(transaction);

            await _context.SaveChangesAsync();

            return result;
        }
    }
 }
