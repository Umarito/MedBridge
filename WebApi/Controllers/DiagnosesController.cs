using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DiagnosesController : ControllerBase
{
    private readonly IDiagnosisService _service;

    public DiagnosesController(IDiagnosisService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await _service.GetByPatientAsync(patientId);
        return Ok(result);
    }

    [HttpGet("patient/{patientId}/active")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetActiveByPatient(int patientId)
    {
        var result = await _service.GetActiveByPatientAsync(patientId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Create(InsertDiagnosisDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] DiagnosisStatus status)
    {
        var result = await _service.UpdateStatusAsync(id, status);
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
