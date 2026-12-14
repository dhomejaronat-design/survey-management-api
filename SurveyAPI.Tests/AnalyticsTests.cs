using Microsoft.AspNetCore.Mvc;
using SurveyAPI.Controllers;
using SurveyAPI.DTOs;

namespace SurveyAPI.Tests
{
    public class AnalyticsTests
    {
        // two people answer: one rates 4 and picks Databases, the other only rates 2
        private static async Task<(int surveyId, int dbOption, int netOption)> SeedAnswers(Data.AppDbContext db)
        {
            var (s, rating, choice) = await TestDb.SeedSurvey(db);
            var api = new ResponseController(db);
            var dbOpt = choice.QuestionOptions[0].Id;

            await api.Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                Answers =
                {
                    new AnswerSubmitDto { QuestionId = rating.Id, AnswerText = "4" },
                    new AnswerSubmitDto { QuestionId = choice.Id, SelectedOptionId = dbOpt }
                }
            });
            await api.Submit(new ResponseSubmitDto
            {
                SurveyId = s.Id,
                Answers = { new AnswerSubmitDto { QuestionId = rating.Id, AnswerText = "2" } }
            });

            return (s.Id, dbOpt, choice.QuestionOptions[1].Id);
        }

        [Fact]
        public async Task Summary_reports_responses_completion_rate_and_average_rating()
        {
            using var db = TestDb.New();
            var (id, _, _) = await SeedAnswers(db);

            var body = TestDb.Body(await new AnalyticsController(db).GetSurveyAnalytics(id));

            Assert.Equal(2, body.GetProperty("totalResponses").GetInt32());
            Assert.Equal(2, body.GetProperty("totalQuestions").GetInt32());
            Assert.Equal(75.0, body.GetProperty("completionRate").GetDouble(), 3);
            Assert.Equal(3.0, body.GetProperty("averageRating").GetDouble(), 3);
        }

        [Fact]
        public async Task Summary_is_zero_when_nobody_has_answered()
        {
            using var db = TestDb.New();
            var (s, _, _) = await TestDb.SeedSurvey(db);

            var body = TestDb.Body(await new AnalyticsController(db).GetSurveyAnalytics(s.Id));

            Assert.Equal(0, body.GetProperty("totalResponses").GetInt32());
            Assert.Equal(0.0, body.GetProperty("completionRate").GetDouble());
        }

        [Fact]
        public async Task Summary_returns_404_for_a_missing_survey()
        {
            using var db = TestDb.New();
            Assert.IsType<NotFoundObjectResult>(await new AnalyticsController(db).GetSurveyAnalytics(12));
        }

        [Fact]
        public async Task Per_question_results_count_votes_for_each_option()
        {
            using var db = TestDb.New();
            var (id, dbOpt, netOpt) = await SeedAnswers(db);

            var body = TestDb.Body(await new AnalyticsController(db).GetQuestionWiseAnalytics(id));
            var choice = body.EnumerateArray().Single(q => q.GetProperty("questionType").GetString() == "MultipleChoice");
            var votes = choice.GetProperty("options").EnumerateArray()
                .ToDictionary(o => o.GetProperty("optionId").GetInt32(), o => o.GetProperty("count").GetInt32());

            Assert.Equal(1, votes[dbOpt]);
            Assert.Equal(0, votes[netOpt]);
        }

        [Fact]
        public async Task Per_question_results_average_the_rating_question()
        {
            using var db = TestDb.New();
            var (id, _, _) = await SeedAnswers(db);

            var body = TestDb.Body(await new AnalyticsController(db).GetQuestionWiseAnalytics(id));
            var rating = body.EnumerateArray().Single(q => q.GetProperty("questionType").GetString() == "Rating");

            Assert.Equal(3.0, rating.GetProperty("averageScore").GetDouble(), 3);
        }
    }
}
