using Microsoft.AspNetCore.Mvc;
using Tdo.Interface;
using Tdo.Models;

namespace Tdo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController: ControllerBase
    {
        private readonly ITodoService _todoService;
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }
        [HttpGet]
        public async Task<ActionResult<List<TodoItem>>> GetAll()
        {
            var items = await _todoService.GetAllAsync();
            return Ok(items);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoItem item)
        {
            var success = await _todoService.UpdateAsync(id, item);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
