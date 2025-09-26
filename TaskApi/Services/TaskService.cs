using System.Runtime.CompilerServices;
using TaskApi.Repositories;

namespace TaskApi.Services
{
    public class TaskService : ITaskService
    {
        private ITaskRepository _repository;
        public TaskService(ITaskRepository repository = null) {
            this._repository = repository;
        }

        public async Task<IList<Models.Task>> GetTasks()
        {
            return await _repository.GetTasks();
        }

        public async Task AddTask(Models.Task model)
        {
             await _repository.AddTask(model);
        }

        public async Task DeleteTask(int taskId)
        {
            await _repository.DeleteTask(taskId);
        }

        public async Task UpdateTaskStatus(int taskId, string taskStatus)
        {
            await _repository.UpdateTaskStatus(taskId, taskStatus);
        }



    }
}
