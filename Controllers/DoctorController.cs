using ClinicaCitas.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitas.Controllers;


[ApiController]
[Route("[controller]")]
public class DoctorController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }


    [Authorize (Roles = "Doctor")]
    [HttpGet]
    [Route("citas/{doctorId}")]
    public async Task<IActionResult> GetAppointmentsByDoctorId([FromRoute] int doctorId)
    {
        var result = await _doctorService.GetAppoimtmentsByDoctorId(doctorId);
        return Ok(result);
    }

    
}