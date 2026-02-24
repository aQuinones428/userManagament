using Microsoft.EntityFrameworkCore;

using userManagament_Domain.Entity;
using UserManagament_Infrastucture.EntityConfig;

namespace UserManagament_Infrastucture.Context
{
    public class userDataContext : DbContext
    {
        public userDataContext(DbContextOptions<userDataContext> options) : base(options)
        {
        }
        public userDataContext()
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Tasks> Task { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfig).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskConfig).Assembly);
        }
    }
}
