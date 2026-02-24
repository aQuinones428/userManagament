using Microsoft.AspNetCore.Mvc;
using System.Collections;
using userManagament_Domain.Dto;
using userManagament_Domain.Interfaces.Services;

namespace UserManagament.Controllers
{
    [ApiController]
    [Route("/api/users")]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserServices userService;

        public UserController(ILogger<UserController> _logger, IUserServices _userService)
        {
            logger = _logger;
            userService = _userService;
        }
        [HttpPost]
        public async Task<IActionResult> createUser(UserDto user)
        {
            try
            {
                var users = await userService.CreateUser(user);
                return Ok(users);
            }
            catch (ArgumentException aex)
            {
                logger.LogError(aex.Message);
                return BadRequest(aex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await userService.GetUsers();
                if (users == null || !users.Any())
                {
                    return NotFound();
                }
                else
                {
                    return Ok(users);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return StatusCode(500, "An error occurred while processing your request.");
            }


        }
    }
}
