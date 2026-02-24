using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using userManagament_Domain.Entity;

namespace UserManagament_Infrastucture.EntityConfig
{
    public class TaskConfig : IEntityTypeConfiguration<Tasks>
    {


        public void Configure(EntityTypeBuilder<Tasks> builder)
        {
            builder.ToTable("TASK");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(100);            
            builder.HasOne(x => x.User).WithMany(z=>z.Task).HasForeignKey(x => x.UserId);
        }
    }
}
