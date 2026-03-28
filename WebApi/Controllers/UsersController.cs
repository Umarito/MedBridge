using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, User, Patient, Doctor")]
    public async Task<IActionResult> Get(string id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("phone/{phone}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetByPhone(string phone)
    {
        var result = await _service.GetByPhoneAsync(phone);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("email/{email}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetByEmail(string email)
    {
        var result = await _service.GetByEmailAsync(email);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(InsertUserDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, User, Patient, Doctor")]
    public async Task<IActionResult> Update(UpdateUserDto dto)
    {
        var result = await _service.UpdateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(string id)
    {
        var result = await _service.DeactivateAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("phone/{phone}/exists")]
    [Authorize(Roles = "Admin, User, Patient, Doctor")]
    public async Task<IActionResult> ExistsByPhone(string phone)
    {
        var result = await _service.ExistsByPhoneAsync(phone);
        return Ok(result);
    }

    [HttpGet("{id}/exists")]
    [Authorize(Roles = "Admin, User, Patient, Doctor")]
    public async Task<IActionResult> Exists(string id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }

    [HttpPatch("{id}/password")]
    [Authorize(Roles = "Admin, User, Patient, Doctor")]
    public async Task<IActionResult> ChangePassword(string id, [FromBody] string newHash)
    {
        var result = await _service.ChangePasswordAsync(id, newHash);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add(InsertUserDto dto)
    {
        var result = await _service.AddAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string userId)
    {
        var result = await _service.DeleteAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paged")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers([FromQuery] UserFilter filter, [FromQuery] PagedQuery pagedQuery, CancellationToken ct)
    {
        var result = await _service.GetAllUsersAsync(filter, pagedQuery, ct);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }
}
