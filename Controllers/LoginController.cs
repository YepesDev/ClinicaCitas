using ClinicaCitas.Data;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using ClinicaCitas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitas.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly ILoginService _loginService;
    private readonly ILogger<LoginController> _logger;

    public LoginController(ILoginService loginService, ILogger<LoginController> logger)
    {
        _loginService = loginService;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost]
    [Route("authentication/usuario")]
    public async Task<IActionResult> LoginAuthentication([FromBody] Login login, CancellationToken ct)
    {
        var result = await _loginService.LoginAuthentication(login, ct);
        return Ok(result);
    }

}
