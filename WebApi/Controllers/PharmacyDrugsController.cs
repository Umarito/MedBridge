using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PharmacyDrugsController : ControllerBase
{
    private readonly IPharmacyDrugService _service;

    public PharmacyDrugsController(IPharmacyDrugService service) => _service = service;

    [HttpGet("drug/{drugId}/available")]
    public async Task<IActionResult> GetAvailableByDrug(int drugId)
    {
        var result = await _service.GetAvailableByDrugAsync(drugId);
        return Ok(result);
    }

    [HttpGet("drug/{drugId}/city/{city}/available")]
    public async Task<IActionResult> GetAvailableInCity(int drugId, string city)
    {
        var result = await _service.GetAvailableInCityAsync(drugId, city);
        return Ok(result);
    }

    [HttpGet("pharmacy/{pharmacyId}")]
    public async Task<IActionResult> GetByPharmacyId(int pharmacyId)
    {
        var result = await _service.GetByPharmacyIdAsync(pharmacyId);
        return Ok(result);
    }

    [HttpPatch("pharmacy/{pharmacyId}/drug/{drugId}/availability")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateAvailability(int pharmacyId, int drugId, [FromQuery] bool isAvailable, [FromQuery] decimal price)
    {
        var result = await _service.UpdateAvailabilityAsync(pharmacyId, drugId, isAvailable, price);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _service.ActivateAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _service.DeactivateAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}/exists")]
    public async Task<IActionResult> Exists(int id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }
}
