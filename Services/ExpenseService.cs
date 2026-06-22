using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories;

namespace ExpenseTrackerAPI.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;

        public ExpenseService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Expense>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Expense> CreateAsync(Expense expense)
        {
            return await _repository.CreateAsync(expense);
        }

        public async Task<Expense?> UpdateAsync(Expense expense)
        {
            return await _repository.UpdateAsync(expense);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
