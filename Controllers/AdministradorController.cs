using System.Security.Claims;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitas.Controllers;

[Authorize]
[ApiController]
[Route("[Controller]")]
public class AdministradorControlle : ControllerBase
{
    private readonly IAdministradorService _administradorService;

    public AdministradorControlle(IAdministradorService administradorService)
    {
        _administradorService = administradorService;
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [Route("crear/usuario")]
    public async Task<IActionResult> InsertNewUser([FromBody] Usuario usuario, CancellationToken ct)
    {
        var result = await _administradorService.CreatedNewUser(usuario, ct);
        return Ok(result);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    [Route("ver/usuarios")]
    public async Task<IActionResult> Getusers()
    {        
        var result = await _administradorService.GetPatients();
        return Ok(result);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    [Route("ver/todas/citas")]
    public async Task<IActionResult> GetAllAppointments()
    {
        var result = await _administradorService.GetAllAppointments();
        return Ok(result);
    }
}