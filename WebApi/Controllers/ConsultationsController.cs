using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsultationsController : ControllerBase
{
    private readonly IConsultationService _service;

    public ConsultationsController(IConsultationService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("appointment/{appointmentId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByAppointmentId(int appointmentId)
    {
        var result = await _service.GetByAppointmentIdAsync(appointmentId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}/messages")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetWithMessages(int id)
    {
        var result = await _service.GetWithMessagesAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("history/patient/{patientId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetHistoryByPatient(int patientId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetHistoryByPatientAsync(patientId, page, size);
        return Ok(result);
    }

    [HttpGet("history/doctor/{doctorId}")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> GetHistoryByDoctor(int doctorId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetHistoryByDoctorAsync(doctorId, page, size);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Create(InsertConsultationDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/start")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Start(int id)
    {
        var result = await _service.StartAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/end")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> End(int id)
    {
        var result = await _service.EndAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/notes")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> UpdateNotes(int id, [FromQuery] string notes, [FromQuery] string? diagnosis, [FromQuery] string? recommendations)
    {
        var result = await _service.UpdateNotesAsync(id, notes, diagnosis, recommendations);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Update(UpdateConsultationDto dto)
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
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}/exists")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Exists(int id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }
}
