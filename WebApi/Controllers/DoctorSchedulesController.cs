using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorSchedulesController : ControllerBase
{
    private readonly IDoctorScheduleService _service;

    public DoctorSchedulesController(IDoctorScheduleService service) => _service = service;

    [HttpGet("doctor/{doctorId}")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> GetByDoctorId(int doctorId)
    {
        var result = await _service.GetByDoctorIdAsync(doctorId);
        return Ok(result);
    }

    [HttpGet("doctor/{doctorId}/day/{day}")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> GetByDoctorAndDay(int doctorId, DayOfWeek day)
    {
        var result = await _service.GetByDoctorAndDayAsync(doctorId, day);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Upsert(DoctorSchedule schedule)
    {
        var result = await _service.UpsertAsync(schedule);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _service.ActivateAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _service.DeactivateAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}/exists")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Exists(int id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }
}
