using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using userManagament_Domain.Dto;

namespace userManagament_Domain.Interfaces.Services
{
    public interface IUserServices
    {
        public Task<IEnumerable<UserDto>> GetUsers();
        public Task<UserDto> CreateUser(UserDto user);
    }
}
