using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyAPI.Data;
using SurveyAPI.Models;

namespace SurveyAPI.Tests
{
    public static class TestDb
    {
        public static AppDbContext New()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        // reads the body of an OkObjectResult (or any ObjectResult) as JSON
        public static JsonElement Body(IActionResult result)
        {
            var obj = Assert.IsAssignableFrom<ObjectResult>(result);
            var opts = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
            return JsonDocument.Parse(JsonSerializer.Serialize(obj.Value, opts)).RootElement;
        }

        // a researcher with one survey: a required rating question and an optional multiple choice question
        public static async Task<(Survey survey, Question rating, Question choice)> SeedSurvey(AppDbContext db)
        {
            var r = new Researcher { FullName = "Test User", Email = "test@unbc.ca", PasswordHash = "x" };
            var s = new Survey { Title = "Course feedback", Researcher = r };
            var rating = new Question { Survey = s, QuestionText = "Rate the course", QuestionType = "Rating", IsRequired = true, OrderNumber = 1 };
            var choice = new Question { Survey = s, QuestionText = "Favourite topic", QuestionType = "MultipleChoice", OrderNumber = 2 };
            choice.QuestionOptions.Add(new QuestionOption { OptionText = "Databases" });
            choice.QuestionOptions.Add(new QuestionOption { OptionText = "Networks" });

            db.AddRange(r, s, rating, choice);
            await db.SaveChangesAsync();
            return (s, rating, choice);
        }
    }
}
