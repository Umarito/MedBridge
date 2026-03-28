using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}/details")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetWithDetails(int id)
    {
        var result = await _service.GetWithDetailsAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByPatient(int patientId, [FromQuery] AppointmentStatus? status, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetByPatientAsync(patientId, status, page, size);
        return Ok(result);
    }

    [HttpGet("doctor/{doctorId}")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> GetByDoctor(int doctorId, [FromQuery] DateTime date)
    {
        var result = await _service.GetByDoctorAsync(doctorId, date);
        return Ok(result);
    }

    [HttpGet("patient/{patientId}/upcoming")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetUpcomingByPatient(int patientId)
    {
        var result = await _service.GetUpcomingByPatientAsync(patientId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> Create(InsertAppointmentDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] AppointmentStatus status)
    {
        var result = await _service.UpdateStatusAsync(id, status);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/cancel")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Cancel(int id, [FromBody] string reason)
    {
        var result = await _service.CancelAsync(id, reason);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("conflict")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> HasConflict([FromQuery] int doctorId, [FromQuery] DateTime scheduledAt)
    {
        var result = await _service.HasConflictAsync(doctorId, scheduledAt);
        return Ok(result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Update(UpdateAppointmentDto dto)
    {
        var result = await _service.UpdateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin, Doctor")]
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
