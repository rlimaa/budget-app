using BudgetApp.Application.Users.Commands.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BudgetApp.API.Models;
using BudgetApp.Application.Users.Commands.LoginUser;
using BudgetApp.Application.Users.Commands.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BudgetApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="command">Login credentials</param>
        /// <returns>JWT token with expiration time</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Ok(new LoginResponseDto
                {
                    Token = result.Token!,
                    Expires = result.Expires!.Value
                });
            }

            return UnprocessableEntity(new ProblemDetails
            {
                Title = "Authentication Failed",
                Detail = result.Error,
                Status = StatusCodes.Status422UnprocessableEntity
            });
        }

        /// <summary>
        /// Registers a new user
        /// </summary>
        /// <param name="command">User registration details</param>
        /// <returns>Returns 201 Created with location header to the new user</returns>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.Success)
            {
                return Created($"/api/users/{result.UserId}", null);
            }

            if (result.Error?.Contains("already in use") == true)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Registration Failed",
                    Detail = result.Error,
                    Status = StatusCodes.Status409Conflict
                });
            }

            return BadRequest(new ProblemDetails
            {
                Title = "Registration Failed",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}
