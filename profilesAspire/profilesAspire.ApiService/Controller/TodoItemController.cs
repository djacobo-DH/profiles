using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using profilesAspire.ApiService.Models;

namespace profilesAspire.ApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemController : ControllerBase
    {
        private readonly TodoContext _context;

        public TodoItemController(TodoContext context)
        {
            _context = context;
        }

        // ✅ GET: api/TodoItem
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
        {
            return await _context.TodoItems.ToListAsync();
        }

        // ✅ GET: api/TodoItem/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetById(long id)
        {
            var todoItem = await _context.TodoItems.FindAsync(id);

            if (todoItem == null)
                return NotFound();

            return todoItem;
        }

        [HttpGet("byEmail/{email}")]
        public async Task<ActionResult<TodoItem>> GetByEmail(string email)
        {
            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Email == email);

            if (todoItem == null)
                return NotFound();

            return todoItem;
        }
        
        // ✅ POST: api/TodoItem
        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create(TodoItem todoItem)
        {
            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = todoItem.Id }, todoItem);
        }

        // ✅ PUT: api/TodoItem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, TodoItem todoItem)
        {
            if (id != todoItem.Id)
                return BadRequest();

            _context.Entry(todoItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoItemExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // ✅ DELETE: api/TodoItem/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
                return NotFound();

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //Verificamos la existencia del usuario
        private bool TodoItemExists(long id)
        {
            return _context.TodoItems.Any(e => e.Id == id);
        }
    }
}
