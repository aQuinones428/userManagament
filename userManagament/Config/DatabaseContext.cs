using UserManagament_Infrastucture.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace UserManagament.Config
{
    public static class DatabaseContext
{
        public static void addDataBaseContext(this IServiceCollection services)
        {
            services.AddDbContext<userDataContext>(static options => options.UseLazyLoadingProxies(true).UseSqlServer(@"Data Source=192.168.2.103\SQLEXPRESS;Initial Catalog=PruebaTecnica;User Id=PruebaTecnica;Password=PruebaTecnica;MultipleActiveResultSets=True;TrustServerCertificate=True;"));
        }
    }
}   
    