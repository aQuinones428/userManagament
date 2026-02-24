using Asopmen_Authenticator_Infrastucture.Context;
using Microsoft.Extensions.Logging;
using userManagament_Domain.Entity;
using userManagament_Domain.Interfaces.Repositories;
using UserManagament_Infrastucture.Context;

namespace UserManagament_Infrastucture.Repository
{
    public class UserRepository : Repository<User>, IUserRepository

    {
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(userDataContext context, ILogger<UserRepository> logger) : base(context)
        {
            _logger = logger;
        }

        public Task<User> save(User entity)
        {            
            return addAsync(entity);
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            return GetAll();
        }
    }
}
