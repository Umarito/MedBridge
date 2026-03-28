using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service) => _service = service;

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("reference/{referenceId}/type/{type}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByReference(int referenceId, PaymentReferenceType type)
    {
        var result = await _service.GetByReferenceAsync(referenceId, type);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("payer/{payerId}")]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> GetByPayer(string payerId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetByPayerAsync(payerId, page, size);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> Create(InsertPaymentDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] PaymentStatus status, [FromQuery] string? externalId)
    {
        var result = await _service.UpdateStatusAsync(id, status, externalId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId}/spent")]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> GetTotalSpent(int patientId)
    {
        var result = await _service.GetTotalSpentAsync(patientId);
        return Ok(result);
    }

    [HttpGet("doctor/{doctorId}/revenue")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> GetRevenueByDoctor(int doctorId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetRevenueByDoctorAsync(doctorId, from, to);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(UpdatePaymentDto dto)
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
