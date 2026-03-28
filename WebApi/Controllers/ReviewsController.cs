using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _service;

    public ReviewsController(IReviewService service) => _service = service;

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("doctor/{doctorId}")]
    public async Task<IActionResult> GetByDoctor(int doctorId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetByDoctorAsync(doctorId, page, size);
        return Ok(result);
    }

    [HttpGet("patient/{patientId}")]
    [Authorize(Roles = "Admin, Patient, Doctor")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await _service.GetByPatientAsync(patientId);
        return Ok(result);
    }

    [HttpGet("consultation/{consultationId}/exists")]
    [Authorize(Roles = "Admin, Patient, Doctor")]
    public async Task<IActionResult> ExistsForConsultation(int consultationId)
    {
        var result = await _service.ExistsForConsultationAsync(consultationId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Patient")]
    public async Task<IActionResult> Create(InsertReviewDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("doctor/{doctorId}/average-rating")]
    public async Task<IActionResult> GetAverageRating(int doctorId)
    {
        var result = await _service.GetAverageRatingAsync(doctorId);
        return Ok(result);
    }

    [HttpGet("doctor/{doctorId}/rating-distribution")]
    public async Task<IActionResult> GetRatingDistribution(int doctorId)
    {
        var result = await _service.GetRatingDistributionAsync(doctorId);
        return Ok(result);
    }

    [HttpPatch("{id}/moderate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Moderate(int id, [FromQuery] bool isApproved)
    {
        var result = await _service.ModerateAsync(id, isApproved);
        return StatusCode(result.StatusCode, result);
    }
}
