using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyAPI.Data;
using SurveyAPI.DTOs;
using SurveyAPI.Models;

namespace SurveyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResponseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Submit([FromBody] ResponseSubmitDto dto)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .FirstOrDefaultAsync(s => s.Id == dto.SurveyId);

            if (survey == null)
            {
                return BadRequest(new { message = "Survey not found." });
            }

            var questionIds = survey.Questions.Select(q => q.Id).ToHashSet();
            if (dto.Answers.Any(a => !questionIds.Contains(a.QuestionId)))
            {
                return BadRequest(new { message = "An answer is for a question that is not in this survey." });
            }

            var answered = dto.Answers
                .Where(a => !string.IsNullOrWhiteSpace(a.AnswerText) || a.SelectedOptionId != null)
                .Select(a => a.QuestionId)
                .ToHashSet();

            var missing = survey.Questions
                .Where(q => q.IsRequired && !answered.Contains(q.Id))
                .Select(q => q.Id)
                .ToList();

            if (missing.Any())
            {
                return BadRequest(new { message = "Some required questions are not answered.", missingQuestionIds = missing });
            }

            var response = new Response
            {
                SurveyId = dto.SurveyId,
                ParticipantName = dto.ParticipantName,
                ParticipantEmail = dto.ParticipantEmail,
                SubmittedAt = DateTime.Now,
                Answers = dto.Answers.Select(a => new Answer
                {
                    QuestionId = a.QuestionId,
                    AnswerText = a.AnswerText,
                    SelectedOptionId = a.SelectedOptionId
                }).ToList()
            };

            _context.Responses.Add(response);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Response submitted successfully",
                responseId = response.Id
            });
        }

        [HttpGet("survey/{surveyId}")]
        public async Task<IActionResult> GetBySurvey(int surveyId)
        {
            var responses = await _context.Responses
                .Where(r => r.SurveyId == surveyId)
                .Select(r => new
                {
                    r.Id,
                    r.SurveyId,
                    r.ParticipantName,
                    r.ParticipantEmail,
                    r.SubmittedAt
                })
                .ToListAsync();

            return Ok(responses);
        }

        [HttpGet("{responseId}")]
        public async Task<IActionResult> GetById(int responseId)
        {
            var response = await _context.Responses
                .Include(r => r.Answers)
                .FirstOrDefaultAsync(r => r.Id == responseId);

            if (response == null)
            {
                return NotFound(new { message = "Response not found." });
            }

            var result = new
            {
                response.Id,
                response.SurveyId,
                response.ParticipantName,
                response.ParticipantEmail,
                response.SubmittedAt,
                Answers = response.Answers.Select(a => new
                {
                    a.Id,
                    a.QuestionId,
                    a.AnswerText,
                    a.SelectedOptionId
                })
            };

            return Ok(result);
        }
    }
}