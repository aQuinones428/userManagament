using AutoMapper;
using Microsoft.Extensions.Logging;
using userManagament_Domain.Dto;
using userManagament_Domain.Entity;
using userManagament_Domain.Interfaces.Repositories;
using userManagament_Domain.Interfaces.Services;
using System.Text.RegularExpressions;

namespace userManagament_Domain.Services
{
    public class UserServices : IUserServices
    {
        private readonly ILogger<UserServices> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase,
            TimeSpan.FromSeconds(1)
        );

        public UserServices(ILogger<UserServices> logger, IUserRepository userRepository, IMapper mapper)
        {
            _logger = logger;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserDto> CreateUser(UserDto userIn)
        {
            IsValidData(userIn);
            var userEntity = _mapper.Map<User>(userIn);
            userEntity = await _userRepository.save(userEntity);
            return _mapper.Map<UserDto>(userEntity);

        }


        private void IsValidData(UserDto userIn)
        {
            if (userIn == null)
            {
                throw new ArgumentNullException("The new user must´t by null");
            }
            if (string.IsNullOrEmpty(userIn.Name) || string.IsNullOrEmpty(userIn.Email))
            {
                throw new ArgumentException("The user must have a name and an email.");
            }
            if (!EmailRegex.IsMatch(userIn.Email))
            {
                throw new ArgumentException("The email format is invalid.");
            }
        }


        public async Task<IEnumerable<UserDto>> GetUsers()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return Enumerable.Empty<UserDto>();
                }
                else
                {
                    return _mapper.Map<IEnumerable<UserDto>>(users);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
    }
}
