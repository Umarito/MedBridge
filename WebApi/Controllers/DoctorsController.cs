using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _service;

    public DoctorsController(IDoctorService service) => _service = service;

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetWithDetails(int id)
    {
        var result = await _service.GetWithDetailsAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged([FromQuery] DoctorFilter filter, [FromQuery] PagedQuery pagedQuery)
    {
        var result = await _service.GetPagedAsync(filter, pagedQuery);
        return Ok(result);
    }

    [HttpGet("clinic/{clinicId}")]
    public async Task<IActionResult> GetByClinicId(int clinicId)
    {
        var result = await _service.GetByClinicIdAsync(clinicId);
        return Ok(result);
    }

    [HttpGet("specialization/{specializationId}")]
    public async Task<IActionResult> GetBySpecialization(int specializationId)
    {
        var result = await _service.GetBySpecializationAsync(specializationId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(InsertDoctorDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Doctor")]
    public async Task<IActionResult> Update(UpdateDoctorDto dto)
    {
        var result = await _service.UpdateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Verify(int id)
    {
        var result = await _service.VerifyAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/rating")]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> UpdateRating(int id, [FromQuery] decimal rating, [FromQuery] int total)
    {
        var result = await _service.UpdateRatingAsync(id, rating, total);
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
