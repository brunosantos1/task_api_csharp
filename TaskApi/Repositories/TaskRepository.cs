namespace TaskApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        public IList<Models.Task> tasks = new List<Models.Task>
            {
                new Models.Task { Id = 1, Title = "Task 1", Description = "Description 1", DueDate = DateTime.Now, Status = "todo" },
                new Models.Task { Id = 2, Title = "Task 2", Description = "Description 2", DueDate = DateTime.Now, Status = "done" }
            };

        public async Task<IList<Models.Task>> GetTasks()
        {
            return await Task.FromResult(this.tasks);
        }

        public async Task AddTask(Models.Task task)
        {
            await Task.Factory.StartNew(() => { 
                Console.WriteLine("starting Task !");
                task.Id = this.tasks.Max(t => t.Id) + 1;
                this.tasks.Add(task);
            });
            Console.WriteLine("after inserted");
        }

        public async Task UpdateTaskStatus(int taskId, string taskStatus)
        {
            var existingTask = this.tasks.FirstOrDefault(t => t.Id == taskId);
            if (existingTask != null)
            {
                existingTask.Status = taskStatus;
            }
        }

        public async Task DeleteTask(int taskId)
        {
            await Task.Factory.StartNew(() => {
                var taskToRemove = this.tasks.FirstOrDefault(t => t.Id == taskId);
                if (taskToRemove != null)
                {
                    this.tasks.Remove(taskToRemove);
                }
            });
            Console.WriteLine("after deleted");
        }
    }
}