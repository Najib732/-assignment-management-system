using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentManagment.Controller;

using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
 [Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _service;
    private readonly AssignmentManagment.Services.TokenService _tokenService;

    public UserController(UserService service, AssignmentManagment.Services.TokenService tokenService)
    {
        _service = service;
        _tokenService = tokenService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<List<UserDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
     [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDTO>> Create([FromBody] UserDTO dto)
    {
        var created = await _service.SetUserAsyncService(0, dto.Name, dto.Email, dto.Password, dto.UserTypeId);
        return Ok(created);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] UserDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Name, email, and password are all required.");

        if (await _service.EmailExistsAsyncService(dto.Email))
            return Conflict("An account with this email already exists.");

        var created = await _service.SetUserAsyncService(0, dto.Name, dto.Email, dto.Password, dto.UserTypeId);

        var token = _tokenService.GenerateToken(created);
        var isHttps = Request.IsHttps;
        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = isHttps,
            SameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddMinutes(60),
            Path = "/"
        });

        return Ok(new AuthResponse { User = created });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest dto)
    {
        var user = await _service.AuthenticateAsyncService(dto.Email, dto.Password);
        if (user == null)
            return Unauthorized("Invalid credentials");

        var token = _tokenService.GenerateToken(user);

        // Set HttpOnly cookie with token. Use Secure + SameSite=None only on HTTPS;
        // over plain http://localhost browsers would reject/strip the cookie otherwise.
        var isHttps = Request.IsHttps;
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isHttps,
            SameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddMinutes(60),
            Path = "/"
        };
        Response.Cookies.Append("jwt", token, cookieOptions);

        // Return user info only (token stored in cookie)
        return Ok(new AuthResponse { User = user });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Clear the cookie
        var isHttps = Request.IsHttps;
        Response.Cookies.Append("jwt", "", new CookieOptions
        {
            HttpOnly = true,
            Secure = isHttps,
            SameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = DateTime.UnixEpoch,
            Path = "/"
        });
        return NoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateUserDTO>> Update(int id, [FromBody] UpdateUserDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateUserAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteUserAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
