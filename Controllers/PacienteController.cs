using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitas.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class PacienteController : ControllerBase
{
    private readonly IPacienteService _pacienteService;
    public PacienteController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    [Authorize(Roles = "Paciente")]
    [HttpPost]
    [Route("registrar/cita")]
    public async Task<IActionResult> RegisterAppoiment([FromBody] Paciente paciente, CancellationToken ct)
    {
        var result = _pacienteService.RegisterAppointment(paciente, ct);
        return Ok(result);
    }

    [Authorize(Roles = "Paciente")]
    [HttpPost]
    [Route("reagendar/cita/{citaId}")]
    public async Task<IActionResult> RescheduleAppoiment(int citaId,[FromBody] Paciente paciente, CancellationToken ct)
    {
        var result = _pacienteService.ReschenduleAppoiment(citaId, paciente, ct);
        return Ok(result);
    }
    
    [Authorize(Roles = "Paciente")]
    [HttpPost]
    [Route("cancelar/cita/{citaId}")]
    public async Task<IActionResult> CancelAppoiment(int citaId, [FromBody] Paciente paciente, CancellationToken ct)
    {
        var result = _pacienteService.CancelAppoiment(citaId, paciente, ct);
        return Ok(result);
    }
}