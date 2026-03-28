using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionItemsController : ControllerBase
{
    private readonly IPrescriptionItemService _service;

    public PrescriptionItemsController(IPrescriptionItemService service) => _service = service;

    [HttpGet("prescription/{prescriptionId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByPrescriptionId(int prescriptionId)
    {
        var result = await _service.GetByPrescriptionIdAsync(prescriptionId);
        return Ok(result);
    }

    [HttpPost("range")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> CreateRange(IEnumerable<PrescriptionItem> items)
    {
        var result = await _service.CreateRangeAsync(items);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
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
