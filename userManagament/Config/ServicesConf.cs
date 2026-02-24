using userManagament_Domain.Interfaces.Repositories;
using userManagament_Domain.Interfaces.Services;
using userManagament_Domain.Services;
using UserManagament_Infrastucture.Repository;

namespace UserManagament.Config
{
    public static class ServicesConf
    {
        public static void AddDependencies(this IServiceCollection services)
        {
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITaskRepository,TaskRepository>();
            services.AddScoped<ITaskServices, TaskServices>();
        }
    }
}
