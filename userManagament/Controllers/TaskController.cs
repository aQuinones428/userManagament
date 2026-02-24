using Microsoft.AspNetCore.Mvc;
using userManagament_Domain.Dto;
using userManagament_Domain.Interfaces.Services;

namespace UserManagament.Controllers
{
    [ApiController]
    [Route("/api/tasks")]
    [Produces("application/json")]
    public class TaskController : ControllerBase
    {

        private readonly ILogger<UserController> logger;
        private readonly ITaskServices taskServices;
        public TaskController(ILogger<UserController> _logger, ITaskServices _taskServices)
        {
            logger = _logger;
            taskServices = _taskServices;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTasks(TaskDto task)
        {
            try
            {                
                return Ok( await taskServices.CreateTasks(task));
            }
            catch (ArgumentException aex)
            {
                logger.LogError(aex.Message);
                return BadRequest(aex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating a task.");
                return StatusCode(500, "An error occurred while creating a task error => " + ex.Message);
            }

        }


        [HttpGet]

        public async Task<IActionResult> GetTasks()
        {
            try
            {
                return Ok(await taskServices.GetTasks());
            }
            catch (ArgumentException aex)
            {
                logger.LogError(aex.Message);
                return BadRequest(aex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating a task.");
                return StatusCode(500, "An error occurred while creating a task error => " + ex.Message);
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> updateState(long id, [FromBody] TaskDto task)
        {
            try
            {
                return Ok(await taskServices.setStatusTasks(id, task));
            }
            catch (ArgumentException aex)
            {
                logger.LogError(aex.Message);
                return BadRequest(aex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating a task.");
                return StatusCode(500, "An error occurred while creating a task error => " + ex.Message);
            }
        }

    }
}
