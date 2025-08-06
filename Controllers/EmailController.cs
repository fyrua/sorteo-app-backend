using Microsoft.AspNetCore.Mvc;
using SorteoApp.Services.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly IEmailService _emailService;

    public EmailController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendTestEmail([FromQuery] string to)
    {
        await _emailService.SendEmailAsync(
            toEmail: to,
            subject: "Correo de prueba",
            body: "<h1>Este es un correo de prueba enviado desde .NET 8</h1>");

        return Ok("Correo enviado correctamente.");
    }
}
