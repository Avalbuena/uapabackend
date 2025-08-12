using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Uapa.Test.Api.Models;
using Uapa.Test.Application.Application.Security;


namespace Uapa.Test.Api.Controllers
{
    [Route("api/autorizacion")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwt;
        public AuthController(IJwtTokenService jwt) => _jwt = jwt;




        /// <summary>
        /// Metodo de autenticación
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req.Username == "admin" && req.Password == "P@ssw0rd")
            {
                var token = _jwt.CreateToken("1", req.Username, new[] { "Admin" });

                return Ok(new { access_token = token, token_type = "Bearer" });
            }

            return Unauthorized(new { message = "Credenciales inválidas" });
        }

    }
}
