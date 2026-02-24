using AutoMapper;
using Microsoft.Extensions.Logging;
using userManagament_Domain.Dto;
using userManagament_Domain.Entity;
using userManagament_Domain.Enum;
using userManagament_Domain.Interfaces.Repositories;
using userManagament_Domain.Interfaces.Services;

namespace userManagament_Domain.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ILogger<TaskServices> logger;
        private readonly IMapper mapper;

        public TaskServices(ILogger<TaskServices> _logger, ITaskRepository taskRepository, IMapper _mapper)
        {
            _taskRepository = taskRepository;
            logger = _logger;
            mapper = _mapper;
        }


        public async Task<Tasks> CreateTasks(TaskDto task)
        {
            try
            {
                validateTask(task);
                var taskEntity = mapper.Map<Tasks>(task);              
                taskEntity.Status = Task_Status.Pending;
                taskEntity.create_date = DateTime.UtcNow.AddHours(-5);
                return await _taskRepository.CreateTasks(taskEntity);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error on class TaskServices method CreateTasks ");
                throw;
            }
        }   

        private void validateTask(TaskDto task)
        {
            if (string.IsNullOrEmpty(task.Title))
            {
                throw new ArgumentException("Task title cannot be null or empty.");
            }
            if (task.User == null)
            {
                throw new ArgumentException("Task user cannot be null or empty.");
            }
            if (task.User.Id == null || task.User.Id == 0)
            {
                throw new ArgumentException("Task userId cannot be null or zero.");
            }
        }

        public async Task<IEnumerable<TaskDto>> GetTasks()
        {
            try
            {
                var tasks = await _taskRepository.GetTasks();
                return mapper.Map<IEnumerable<TaskDto>>(tasks);
            }

            catch (Exception ex)
            {
                logger.LogError(ex, "Error on class TaskServices method GetTasks ");
                throw;
            }
        }

        public async Task<Tasks> setStatusTasks(long taskid,TaskDto task)
        {
            try
            {
                validateTask(task);
                var taskEntity = await _taskRepository.GetTaskById(taskid);
                
                if (taskEntity == null) {                     
                    throw new ArgumentException("Task not found.");
                }

                if (task.NewStatus == Task_Status.Done 
                    && task.Status == Task_Status.Pending.ToString()) { 
                    throw new ArgumentException("Task cannot be set to Completed if it is still Pending.");
                }
                taskEntity.Status = task.NewStatus;
                return await _taskRepository.setStatusTasks(taskEntity);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error on class TaskServices method setStatusTasks ");
                throw;
            }
        }

    }
}
