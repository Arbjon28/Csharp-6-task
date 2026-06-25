using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixthTask.Models;

namespace SixthTask.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private static List<ToDo> todo = new List<ToDo>()
        {
            new ToDo
            {
                Id = 1,
                Title = "Programming",
                Description = "Work on ASP.NET Core project & practice CRUD operations",
                IsCompleted = true
            },
            new ToDo
            {
                Id = 2,
                Title = "Gym",
                Description = "Full body workout: biceps, triceps, 30 min running cardio",
                IsCompleted = false
            },
            new ToDo
            {
                Id = 3,
                Title = "Course Assignment",
                Description = "Complete the SixthTask project and finish required tasks",
                IsCompleted = true
            },
            new ToDo
            {
                Id = 4,
                Title = "Preparing For Analyse 2 Exam",
                Description = "Learning Double Integrals and Differential Equations",
                IsCompleted = false
            }
        };

        [HttpGet]
        public ActionResult<List<ToDo>> GetTasks()
        {
            return Ok(todo);
        }

        [HttpGet("{id}")]
        public ActionResult<ToDo> GetTaskById(int id)
        {
            var task = todo.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public ActionResult<ToDo> AddTask([FromBody] ToDo newTask)
        {
            if (newTask == null)
                return BadRequest();

            if (todo.Any(x => x.Id == newTask.Id))
                return BadRequest("A task with this Id already exists.");

            todo.Add(newTask);

            return CreatedAtAction(
                nameof(GetTaskById),
                new { id = newTask.Id },
                newTask);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] ToDo updatedTask)
        {
            var task = todo.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.IsCompleted = updatedTask.IsCompleted;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = todo.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            todo.Remove(task);

            return NoContent();
        }
    }
}


