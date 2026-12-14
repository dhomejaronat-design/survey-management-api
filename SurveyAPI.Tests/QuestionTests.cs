using Microsoft.AspNetCore.Mvc;
using SurveyAPI.Controllers;
using SurveyAPI.DTOs;
using SurveyAPI.Models;

namespace SurveyAPI.Tests
{
    public class QuestionTests
    {
        [Fact]
        public async Task Create_needs_an_existing_survey()
        {
            using var db = TestDb.New();
            var res = await new QuestionController(db).Create(new QuestionCreateDto { SurveyId = 3, QuestionText = "Why?", QuestionType = "Text" });

            Assert.IsType<BadRequestObjectResult>(res);
        }

        [Fact]
        public async Task GetBySurvey_sorts_by_order_number()
        {
            using var db = TestDb.New();
            var (s, _, _) = await TestDb.SeedSurvey(db);
            var api = new QuestionController(db);
            await api.Create(new QuestionCreateDto { SurveyId = s.Id, QuestionText = "First", QuestionType = "Text", OrderNumber = 0 });

            var res = await api.GetBySurvey(s.Id);
            var list = Assert.IsAssignableFrom<List<Question>>(Assert.IsType<OkObjectResult>(res).Value);

            Assert.Equal(new[] { "First", "Rate the course", "Favourite topic" }, list.Select(q => q.QuestionText));
        }

        [Fact]
        public async Task Delete_returns_404_for_a_missing_question()
        {
            using var db = TestDb.New();
            Assert.IsType<NotFoundObjectResult>(await new QuestionController(db).Delete(42));
        }
    }
}
