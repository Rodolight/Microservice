using Mango.MessageBus;
using Mango.Services.AuthAPI.Models.Dto;
using Mango.Services.AuthAPI.RabbitMQSender;
using Mango.Services.AuthAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.AuthAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthAPIController(IAuthService authService, IMessageBus messageBus, IConfiguration configuration) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IMessageBus  _messageBus = messageBus;
        private readonly IConfiguration _configuration = configuration;
        protected ResponseDto _response = new();

        // POST: Register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDto model)
        {
            var errorMessage = await _authService.Register(model);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                _response.IsSuccess = false;
                _response.Message = errorMessage;
                return BadRequest(_response);
            }
            await _messageBus.PublishMessage(model.Email!, _configuration.GetValue<string>("TopicAndQueueNames:RegisterUserQueue")!);
            return Ok(_response);
        }

          // POST: Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var loginResponse = await _authService.Login(model);

            if(loginResponse.User == null)
            {
                _response.Result = null;
                _response.IsSuccess = false;
                _response.Message = "Username or Password is incorrect.";
                return BadRequest(_response);
            }
            _response.Result =  loginResponse;
            return Ok(_response);
        }

        // POST: Assign Role
        [HttpPost("AssignRole")]
        public async Task<IActionResult> AssignRole([FromBody] RegistrationRequestDto model)
        {
            var AssignRoleSuccessful = await _authService.AssignRole(model.Email!, model.Role!.ToUpper());

            if(!AssignRoleSuccessful)
            {
                _response.Result = null;
                _response.IsSuccess = false;
                _response.Message = "Error encountered.";
                return BadRequest(_response);
            }
            return Ok(_response);
        }
    }
}
