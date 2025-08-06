using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SorteoApp.Models.Dtos;
using SorteoApp.Models.Entities;
using SorteoApp.Services.Interfaces;

namespace SorteoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncriptionsController : ControllerBase
    {
        private readonly IInscriptionService _service;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _environment;

        public IncriptionsController(
            IInscriptionService service,
            IEmailService emailService,
            IWebHostEnvironment environment)
        {
            _service = service;
            _emailService = emailService;
            _environment = environment;
        }

        // 🟢 Crear inscripción (público)
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Inscription>> Create([FromForm] InscriptionFormDto model)
        {
            if (model.File == null || model.File.Length == 0)
                return BadRequest("A document file is required.");

            var age = DateTime.Today.Year - model.BirthDate.Year;
            if (model.BirthDate > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
                return BadRequest("You must be at least 18 years old to register.");

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(model.File.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
                return BadRequest("Only PDF or image files (.pdf, .jpg, .jpeg, .png) are allowed.");

            const long maxFileSize = 2 * 1024 * 1024;
            if (model.File.Length > maxFileSize)
                return BadRequest("The file size must not exceed 2 MB.");

            var uploadsFolder = Path.Combine(_environment.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var inscription = new Inscription
            {
                DocumentType = model.DocumentType,
                DocumentNumber = model.DocumentNumber,
                FirstName = model.FirstName,
                LastName = model.LastName,
                BirthDate = model.BirthDate,
                Address = model.Address,
                Phone = model.Phone,
                Email = model.Email,
                Status = model.Status,
                RequestDate = DateTime.UtcNow,
                DocumentPath = Path.Combine("Uploads", uniqueFileName).Replace("\\", "/")
            };

            var created = await _service.CreateAsync(inscription);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // 🔐 Solo admin puede ver todos
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllForAdmin()
        {
            var inscriptions = await _service.GetAllAsync();
            return Ok(inscriptions);
        }

        // 🔐 Admin o dueño puede ver
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Inscription>> GetById(int id)
        {
            var inscription = await _service.GetByIdAsync(id);
            if (inscription == null)
                return NotFound();

            var userEmail = User.Identity?.Name;

            if (User.IsInRole("Admin") || inscription.Email == userEmail)
                return Ok(inscription);

            return Forbid("You are not allowed to access this inscription.");
        }

        // 🔐 Solo admin descarga
        [Authorize(Roles = "Admin")]
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var inscription = await _service.GetByIdAsync(id);
            if (inscription == null || string.IsNullOrEmpty(inscription.DocumentPath))
                return NotFound("Inscription or file not found.");

            var filePath = Path.Combine(_environment.ContentRootPath, inscription.DocumentPath);
            if (!System.IO.File.Exists(filePath))
                return NotFound("File does not exist on the server.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var contentType = "application/octet-stream";
            var fileName = Path.GetFileName(filePath);

            return File(fileBytes, contentType, fileName);
        }

        // 🔐 Admin puede aceptar o rechazar y se envía correo
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
        {
            var updated = await _service.UpdateStatusAsync(id, newStatus);
            if (!updated)
                return NotFound("Inscription not found or status not updated.");

            var inscription = await _service.GetByIdAsync(id);
            if (inscription != null)
            {
                var subject = "Estado de tu inscripción al sorteo";
                var body = $"Hola {inscription.FirstName}, tu solicitud ha sido *{newStatus.ToUpper()}*.";

                await _emailService.SendEmailAsync(inscription.Email, subject, body);
            }

            return NoContent();
        }
    }
}
