using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;
using System.Security.Claims;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserInterface _userInterface;
        private readonly IHttpContextAccessor _context;
        public UserController(IUserInterface userInterface,IHttpContextAccessor context) { 
            _userInterface = userInterface;
            _context = context;
        }
        // GET: api/<UserController>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<GetUserDTO>>> GetAllUsersAsync(CancellationToken token)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var users=await _userInterface.GetAllUsersAsync(userRole,token);
            if (users == null)
            {
                return NotFound();
            }
            return Ok(users);
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<GetUserDTO>> Get(Guid id,CancellationToken token)
        {
            var user = await _userInterface.GetUserByIdAsync(id, token);
            if (user == null) { return NotFound(); }
            return Ok(user);
        }
        
        // POST api/<UserController>
        [HttpPost("addUser")]
        public async Task<ActionResult> AddUserAsync([FromBody]CreateUserDTO user,CancellationToken token)
        {
            var newuser=await _userInterface.AddUserAsync(user, token);
            if (newuser == (null,null)) { return BadRequest(); }
            var options = new CookieOptions
            {
                HttpOnly = true
            };
            _context.HttpContext.Response.Cookies.Append("my_cookies", newuser.Item1, options);
            return Ok(newuser.Item2);
        }
        [HttpPost("logIn")]
        public async Task<ActionResult<string>> LogIn([FromBody]LogInDTO logUser,CancellationToken token)
        {
            var jwtToken = await _userInterface.LogInAsync(logUser, token);
            if (jwtToken == null) {return NotFound(); }
            var options = new CookieOptions
            {
                HttpOnly = true
            };
            _context.HttpContext.Response.Cookies.Append("my_cookies", jwtToken, options);
            return Ok(jwtToken);
        }

        // PUT api/<UserController>/5
        [HttpPatch("{id}")]
        [Authorize]
        public async Task<ActionResult<GetUserDTO>> UpdateUser(Guid id, [FromBody] UpdateUserDTO updateUser,CancellationToken token)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userRole != "Admin")
            {
                if (userId != id.ToString()) { return Forbid(); }
            }
            var updatedUser=await _userInterface.UpdateUserAsync(userRole,id,updateUser, token);
            if (updatedUser == null) { return BadRequest(); }
            return Ok(updatedUser);
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult> DeleteUser(Guid id,CancellationToken token)
        {
            var isUserDel=await _userInterface.DeleteUserAsync(id,token);
            if (isUserDel) { return Ok(); }
            else {  return BadRequest(); }

        }
    }
}
