using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {


        private readonly ILogger<TaskController> _logger;
        private  ITaskService _service;

        public TaskController(ILogger<TaskController> logger, ITaskService service = null)
        {
            _logger = logger;
            this._service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tasks = await this._service.GetTasks();
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] Models.Task model)
        {
            await this._service.AddTask(model);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this._service.DeleteTask(id);
            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto body)
        {
            await this._service.UpdateTaskStatus(id, body.Status);
            return Ok();
        }

    }


    
}
