using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _service;

    public PrescriptionsController(IPrescriptionService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}/details")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetWithItems(int id)
    {
        var result = await _service.GetWithItemsAsync(id);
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

    [HttpGet("consultation/{consultationId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByConsultation(int consultationId)
    {
        var result = await _service.GetByConsultationAsync(consultationId);
        return StatusCode(result.StatusCode, result);
    }

    public class InsertPrescriptionWithItemsRequest
    {
        public Prescription Prescription { get; set; } = null!;
        public List<PrescriptionItem> Items { get; set; } = new();
    }

    [HttpPost("with-items")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> CreateWithItems([FromBody] InsertPrescriptionWithItemsRequest req)
    {
        var result = await _service.CreateWithItemsAsync(req.Prescription, req.Items);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] PrescriptionStatus status)
    {
        var result = await _service.UpdateStatusAsync(id, status);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Update(UpdatePrescriptionDto dto)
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
