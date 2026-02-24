using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using userManagament_Domain.Dto;
using userManagament_Domain.Entity;

namespace userManagament_Domain.Interfaces.Services
{
    public interface ITaskServices
    {
        Task<IEnumerable<TaskDto>> GetTasks();
        Task<Tasks> CreateTasks(TaskDto task);
        Task<Tasks> setStatusTasks(long taskid, TaskDto task);
    }
}
