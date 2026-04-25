using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoItemsController : ControllerBase
    {
        static List<TodoItem> items = new List<TodoItem>()
        {
            new TodoItem { Id = 1, Name = "Learn ASP.NET", IsComplete = false },
            new TodoItem { Id = 2, Name = "Finish Homework", IsComplete = true }
        };

        [HttpGet]
        public ActionResult<List<TodoItem>> GetAll()
        {
            return items;
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            return item;
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem item)
        {
            item.Id = items.Max(x => x.Id) + 1;
            items.Add(item);

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }
    }
}