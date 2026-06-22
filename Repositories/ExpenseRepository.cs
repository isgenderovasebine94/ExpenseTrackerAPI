using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Expense>> GetAllAsync()
        {
            return await _context.Expenses.ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.Expenses
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Expense> CreateAsync(Expense expense)
        {
            _context.Expenses.Add(expense);

            await _context.SaveChangesAsync();

            return expense;
        }

        public async Task<Expense?> UpdateAsync(Expense expense)
        {
            var existingExpense =
                await _context.Expenses
                .FirstOrDefaultAsync(x => x.Id == expense.Id);

            if (existingExpense == null)
                return null;

            existingExpense.Title = expense.Title;
            existingExpense.Amount = expense.Amount;
            existingExpense.Category = expense.Category;

            await _context.SaveChangesAsync();

            return existingExpense;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var expense =
                await _context.Expenses
                .FirstOrDefaultAsync(x => x.Id == id);

            if (expense == null)
                return false;

            _context.Expenses.Remove(expense);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
