using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmandaNoty.Data;
using AmandaNoty.Models;

namespace AmandaNoty.Controllers
{
    [ApiController]
    [Route("api/dockets")]
    public class DocketsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public DocketsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost("{id}/assessments")]
        [Authorize]
        public async Task<IActionResult> AddAssessment(int id, [FromBody] Assessment assessment)
        {
            var docket = await _db.Dockets
                .Include(d => d.Documents)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (docket == null) return NotFound();

            assessment.DocketId = id;
            assessment.Timestamp = DateTime.UtcNow;
            assessment.OfficerId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            _db.Assessments.Add(assessment);

            if (assessment.Action == "Approved")
            {
                // Simple check: ensure at least one required document exists on the docket
                var missingRequired = await _db.RequiredDocumentTypes
                    .Where(r => r.IsMandatory)
                    .ToListAsync();

                bool hasRequired = docket.Documents != null && docket.Documents.Any(d => d.IsRequired);
                if (missingRequired.Any() && !hasRequired)
                {
                    await _db.SaveChangesAsync();
                    return Conflict(new { message = "Cannot approve: required documents are missing." });
                }

                docket.Status = DocketStatus.Closed;
            }

            await _db.SaveChangesAsync();
            return Ok(assessment);
        }

        [HttpPost("{id}/documents")]
        [Authorize]
        public async Task<IActionResult> UploadDocument(int id, IFormFile file, [FromForm] bool isRequired = false)
        {
            var docket = await _db.Dockets.FindAsync(id);
            if (docket == null) return NotFound();

            if (file == null || file.Length == 0) return BadRequest("file missing");

            var uploads = Path.Combine(_env.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            var filename = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var path = Path.Combine(uploads, filename);
            using(var stream = System.IO.File.Create(path))
            {
                await file.CopyToAsync(stream);
            }

            var doc = new Document
            {
                DocketId = id,
                FileName = file.FileName,
                FilePath = path,
                ContentType = file.ContentType,
                UploadedByOfficerId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                IsRequired = isRequired
            };

            _db.Documents.Add(doc);
            await _db.SaveChangesAsync();

            return Ok(doc);
        }
    }
}
