using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using userManagament_Domain.Entity;

namespace userManagament_Domain.Interfaces.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Entity.Tasks>> GetTasks();
        Task<Entity.Tasks> GetTaskById(long id);
        Task<Entity.Tasks> CreateTasks(Entity.Tasks task);
        Task<Entity.Tasks> setStatusTasks(Tasks task);
    }
}
