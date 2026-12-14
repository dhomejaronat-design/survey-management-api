using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyAPI.Data;
using SurveyAPI.DTOs;
using SurveyAPI.Models;

namespace SurveyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResearcherController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResearcherController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] ResearcherRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || dto.Password.Length < 8)
            {
                return BadRequest(new { message = "Email is required and password must be at least 8 characters." });
            }

            var email = dto.Email.Trim().ToLower();

            if (await _context.Researchers.AnyAsync(r => r.Email == email))
            {
                return BadRequest(new { message = "Email already exists." });
            }

            var researcher = new Researcher
            {
                FullName = dto.FullName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.Now
            };

            _context.Researchers.Add(researcher);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Researcher registered successfully",
                researcherId = researcher.Id,
                researcher.FullName,
                researcher.Email
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] ResearcherLoginDto dto)
        {
            var email = (dto.Email ?? "").Trim().ToLower();
            var researcher = await _context.Researchers.FirstOrDefaultAsync(r => r.Email == email);

            if (researcher == null || !BCrypt.Net.BCrypt.Verify(dto.Password, researcher.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(new
            {
                message = "Login successful",
                researcherId = researcher.Id,
                fullName = researcher.FullName,
                email = researcher.Email
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var researcher = await _context.Researchers
                .Select(r => new
                {
                    r.Id,
                    r.FullName,
                    r.Email,
                    r.CreatedAt
                })
                .FirstOrDefaultAsync(r => r.Id == id);

            if (researcher == null)
            {
                return NotFound(new { message = "Researcher not found." });
            }

            return Ok(researcher);
        }
    }
}
