using Asopmen_Authenticator_Infrastucture.Context;
using Microsoft.Extensions.Logging;
using userManagament_Domain.Entity;
using userManagament_Domain.Interfaces.Repositories;
using UserManagament_Infrastucture.Context;

namespace UserManagament_Infrastucture.Repository
{
    public class TaskRepository : Repository<Tasks>, ITaskRepository
    {
        private readonly ILogger<TaskRepository> _logger;
        public TaskRepository(userDataContext context, ILogger<TaskRepository> logger) : base(context)
        {
            _logger = logger;
        }


        public Task<IEnumerable<Tasks>> GetTasks()
        {
            return GetAll();
        }

        public  Task<Tasks> CreateTasks(Tasks task)
        {
            return  addAsync(task);
        }

        public Task<Tasks> setStatusTasks(Tasks task)
        {
            return updateAsync(task);
        }

        public Task<Tasks> GetTaskById(long id)
        {
            return GetAsync(x => x.Id == id);
        }
    }
}
