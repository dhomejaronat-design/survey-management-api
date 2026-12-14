using Microsoft.AspNetCore.Mvc;
using SurveyAPI.Controllers;
using SurveyAPI.DTOs;
using SurveyAPI.Models;

namespace SurveyAPI.Tests
{
    public class SurveyTests
    {
        [Fact]
        public async Task Create_needs_an_existing_researcher()
        {
            using var db = TestDb.New();
            var res = await new SurveyController(db).Create(new SurveyCreateDto { Title = "x", ResearcherId = 99 });

            Assert.IsType<BadRequestObjectResult>(res);
            Assert.Empty(db.Surveys);
        }

        [Fact]
        public async Task Create_then_get_by_id_returns_the_survey()
        {
            using var db = TestDb.New();
            var r = new Researcher { FullName = "A", Email = "a@unbc.ca" };
            db.Researchers.Add(r);
            await db.SaveChangesAsync();
            var api = new SurveyController(db);

            await api.Create(new SurveyCreateDto { Title = "Sleep study", ResearcherId = r.Id });
            var id = db.Surveys.Single().Id;
            var body = TestDb.Body(await api.GetById(id));

            Assert.Equal("Sleep study", body.GetProperty("Title").GetString());
        }

        [Fact]
        public async Task Full_survey_lists_questions_in_order_with_their_options()
        {
            using var db = TestDb.New();
            var (s, rating, choice) = await TestDb.SeedSurvey(db);
            rating.OrderNumber = 5;
            await db.SaveChangesAsync();

            var res = await new SurveyController(db).GetFullSurvey(s.Id);
            var full = Assert.IsType<SurveyFullDto>(Assert.IsType<OkObjectResult>(res).Value);

            Assert.Equal(new[] { choice.Id, rating.Id }, full.Questions.Select(q => q.Id));
            Assert.Equal(2, full.Questions[0].QuestionOptions.Count);
        }

        [Fact]
        public async Task GetByResearcher_only_returns_their_surveys()
        {
            using var db = TestDb.New();
            await TestDb.SeedSurvey(db);
            var other = new Researcher { FullName = "B", Email = "b@unbc.ca" };
            db.Surveys.Add(new Survey { Title = "Not mine", Researcher = other });
            await db.SaveChangesAsync();

            var body = TestDb.Body(await new SurveyController(db).GetByResearcher(other.Id));

            Assert.Equal(1, body.GetArrayLength());
            Assert.Equal("Not mine", body[0].GetProperty("Title").GetString());
        }

        [Fact]
        public async Task Update_changes_title_and_description()
        {
            using var db = TestDb.New();
            var (s, _, _) = await TestDb.SeedSurvey(db);

            await new SurveyController(db).Update(s.Id, new SurveyUpdateDto { Title = "New title", Description = "New text" });

            Assert.Equal("New title", db.Surveys.Single().Title);
            Assert.Equal("New text", db.Surveys.Single().Description);
        }

        [Fact]
        public async Task Update_and_delete_return_404_for_a_missing_survey()
        {
            using var db = TestDb.New();
            var api = new SurveyController(db);

            Assert.IsType<NotFoundObjectResult>(await api.Update(7, new SurveyUpdateDto { Title = "x" }));
            Assert.IsType<NotFoundObjectResult>(await api.Delete(7));
        }

        [Fact]
        public async Task Delete_removes_the_survey()
        {
            using var db = TestDb.New();
            var (s, _, _) = await TestDb.SeedSurvey(db);

            Assert.IsType<OkObjectResult>(await new SurveyController(db).Delete(s.Id));
            Assert.Empty(db.Surveys);
        }
    }
}
