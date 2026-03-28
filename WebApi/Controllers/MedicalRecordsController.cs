using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _service;

    public MedicalRecordsController(IMedicalRecordService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByPatient(int patientId, [FromQuery] MedicalRecordType? type)
    {
        var result = await _service.GetByPatientAsync(patientId, type);
        return Ok(result);
    }

    [HttpGet("patient/{patientId}/shared")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> GetSharedWithDoctor(int patientId)
    {
        var result = await _service.GetSharedWithDoctorAsync(patientId);
        return Ok(result);
    }

    [HttpGet("consultation/{consultationId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByConsultation(int consultationId)
    {
        var result = await _service.GetByConsultationAsync(consultationId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Create(InsertMedicalRecordDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/share")]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> UpdateShareStatus(int id, [FromQuery] bool isShared)
    {
        var result = await _service.UpdateShareStatusAsync(id, isShared);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId}/size")]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> GetTotalSizeByPatient(int patientId)
    {
        var result = await _service.GetTotalSizeByPatientAsync(patientId);
        return Ok(result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Update(UpdateMedicalRecordDto dto)
    {
        var result = await _service.UpdateAsync(dto);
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
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Exists(int id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }
}
