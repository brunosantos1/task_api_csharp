using System.Runtime.CompilerServices;
using TaskApi.Repositories;

namespace TaskApi.Services
{
    public interface ITaskService
    {

        public Task<IList<Models.Task>> GetTasks();

        public Task AddTask(Models.Task model);

        public Task DeleteTask(int taskId);
        public Task UpdateTaskStatus(int taskId, string taskStatus);

    }
}
