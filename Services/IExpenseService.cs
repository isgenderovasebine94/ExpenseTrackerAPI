using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Services
{
    public interface IExpenseService
    {
        Task<List<Expense>> GetAllAsync();

        Task<Expense?> GetByIdAsync(int id);

        Task<Expense> CreateAsync(Expense expense);

        Task<Expense?> UpdateAsync(Expense expense);

        Task<bool> DeleteAsync(int id);
    }
}
