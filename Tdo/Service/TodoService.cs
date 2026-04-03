using Microsoft.EntityFrameworkCore;
using Tdo.Data;
using Tdo.Interface;
using Tdo.Models;

namespace Tdo.Service
{
    public class TodoService:  ITodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) => _context = context;

        public async Task<List<TodoItem>> GetAllAsync() =>
            await _context.TodoItems.AsNoTracking().ToListAsync();

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            return await _context.TodoItems.FindAsync(id);
        }
        public async Task<TodoItem> CreateAsync(TodoItem item)
        {
            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateAsync(int id, TodoItem item)
        {
            var existingItem = await _context.TodoItems.FindAsync(id);
            if (existingItem == null) return false;
            existingItem.Title = item.Title;
            existingItem.IsCompleted = item.IsCompleted;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
