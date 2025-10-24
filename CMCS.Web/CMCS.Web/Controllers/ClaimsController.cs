using CMCS.Web.Data;
using CMCS.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace CMCS.Web.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClaimsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lecturer view: List own claims
        public async Task<IActionResult> MyClaims()
        {
            var claims = await _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Documents)
                .ToListAsync();

            return View(claims);
        }
        // View to submit a claim
        [HttpGet]
        public IActionResult Submit()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Submit(decimal hoursWorked, decimal hourlyRate, IFormFile documentFile)
        {
            var lecturer = await _context.Users.FirstAsync(u => u.Role == Role.Lecturer);

            if (hoursWorked <= 0 || hourlyRate <= 0)
            {
                ModelState.AddModelError("", "Hours and Hourly Rate must be greater than 0");
                return View();
            }

            var claim = new Claim
            {
                LecturerId = lecturer.Id,
                HoursWorked = hoursWorked,
                HourlyRate = hourlyRate,
                TotalAmount = hoursWorked * hourlyRate,
                Status = ClaimStatus.Pending
            };

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            if (documentFile != null)
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var filePath = Path.Combine(uploadsFolder, documentFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await documentFile.CopyToAsync(stream);
                }

                var document = new Document
                {
                    ClaimId = claim.ClaimId,
                    FileName = documentFile.FileName,
                    StoredFilePath = filePath,
                    FileType = documentFile.ContentType
                };

                _context.Documents.Add(document);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Claim submitted successfully!";
            return RedirectToAction(nameof(MyClaims));
        }
    }
}
