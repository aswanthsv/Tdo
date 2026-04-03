using Tdo.Models;

namespace Tdo.Interface
{
    public interface ITodoService
    {
        Task<List<TodoItem>> GetAllAsync();
        Task<TodoItem?> GetByIdAsync(int id);
        Task<TodoItem> CreateAsync(TodoItem item);
        Task<bool> UpdateAsync(int id, TodoItem item);
    }
}
