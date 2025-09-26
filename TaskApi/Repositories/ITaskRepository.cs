namespace TaskApi.Repositories
{
    public interface ITaskRepository
    {


        public Task<IList<Models.Task>> GetTasks();

        public Task AddTask(Models.Task task);

        public Task UpdateTaskStatus(int taskId, string taskStatus);

        public Task DeleteTask(int taskId);
    }
}