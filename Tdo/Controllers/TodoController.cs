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

        [HttpPost]
        public async Task<IActionResult> Post(TodoItem item) =>
                        Ok(await _todoService.CreateAsync(item));

    }
}
