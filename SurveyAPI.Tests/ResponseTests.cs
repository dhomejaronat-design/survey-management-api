using Microsoft.AspNetCore.Mvc;
using SurveyAPI.Controllers;
using SurveyAPI.DTOs;

namespace SurveyAPI.Tests
{
    public class ResponseTests
    {
        [Fact]
        public async Task Submit_saves_the_response_with_its_answers()
        {
            using var db = TestDb.New();
            var (s, rating, choice) = await TestDb.SeedSurvey(db);

            var res = await new ResponseController(db).Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                ParticipantName = "Sam",
                Answers =
                {
                    new AnswerSubmitDto { QuestionId = rating.Id, AnswerText = "4" },
                    new AnswerSubmitDto { QuestionId = choice.Id, SelectedOptionId = choice.QuestionOptions[0].Id }
                }
            });

            Assert.IsType<OkObjectResult>(res);
            Assert.Single(db.Responses);
            Assert.Equal(2, db.Answers.Count());
            Assert.All(db.Answers, a => Assert.Equal(db.Responses.Single().Id, a.ResponseId));
        }

        [Fact]
        public async Task Submit_rejects_a_missing_required_answer_and_saves_nothing()
        {
            using var db = TestDb.New();
            var (s, _, choice) = await TestDb.SeedSurvey(db);

            var res = await new ResponseController(db).Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                Answers = { new AnswerSubmitDto { QuestionId = choice.Id, SelectedOptionId = choice.QuestionOptions[1].Id } }
            });

            Assert.IsType<BadRequestObjectResult>(res);
            Assert.Empty(db.Responses);
            Assert.Empty(db.Answers);
        }

        [Fact]
        public async Task Submit_counts_a_blank_answer_as_missing()
        {
            using var db = TestDb.New();
            var (s, rating, _) = await TestDb.SeedSurvey(db);

            var res = await new ResponseController(db).Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                Answers = { new AnswerSubmitDto { QuestionId = rating.Id, AnswerText = "  " } }
            });

            Assert.IsType<BadRequestObjectResult>(res);
        }

        [Fact]
        public async Task Submit_rejects_an_answer_to_another_surveys_question()
        {
            using var db = TestDb.New();
            var (s, rating, _) = await TestDb.SeedSurvey(db);
            var (_, otherRating, _) = await TestDb.SeedSurvey(db);

            var res = await new ResponseController(db).Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                Answers =
                {
                    new AnswerSubmitDto { QuestionId = rating.Id, AnswerText = "5" },
                    new AnswerSubmitDto { QuestionId = otherRating.Id, AnswerText = "1" }
                }
            });

            Assert.IsType<BadRequestObjectResult>(res);
            Assert.Empty(db.Responses);
        }

        [Fact]
        public async Task Submit_rejects_an_unknown_survey()
        {
            using var db = TestDb.New();
            var res = await new ResponseController(db).Submit(new ResponseSubmitDto { SurveyId = 404 });

            Assert.IsType<BadRequestObjectResult>(res);
        }
    }
}
