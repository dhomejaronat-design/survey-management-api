using Microsoft.AspNetCore.Mvc;
using SurveyAPI.Controllers;
using SurveyAPI.DTOs;

namespace SurveyAPI.Tests
{
    public class ResearcherTests
    {
        private static ResearcherRegisterDto Reg(string email = "ronat@unbc.ca", string pw = "password123") =>
            new() { FullName = "Ronat", Email = email, Password = pw };

        [Fact]
        public async Task Register_stores_a_bcrypt_hash_not_the_password()
        {
            using var db = TestDb.New();
            var api = new ResearcherController(db);

            Assert.IsType<OkObjectResult>(await api.Register(Reg()));

            var saved = db.Researchers.Single();
            Assert.NotEqual("password123", saved.PasswordHash);
            Assert.StartsWith("$2", saved.PasswordHash);
            Assert.True(BCrypt.Net.BCrypt.Verify("password123", saved.PasswordHash));
        }

        [Fact]
        public async Task Register_rejects_a_duplicate_email_in_any_case()
        {
            using var db = TestDb.New();
            var api = new ResearcherController(db);

            await api.Register(Reg("ronat@unbc.ca"));
            var res = await api.Register(Reg("RONAT@unbc.ca"));

            Assert.IsType<BadRequestObjectResult>(res);
            Assert.Equal(1, db.Researchers.Count());
        }

        [Fact]
        public async Task Register_rejects_a_short_password()
        {
            using var db = TestDb.New();
            var res = await new ResearcherController(db).Register(Reg(pw: "short"));

            Assert.IsType<BadRequestObjectResult>(res);
            Assert.Empty(db.Researchers);
        }

        [Fact]
        public async Task Login_works_with_the_right_password()
        {
            using var db = TestDb.New();
            var api = new ResearcherController(db);
            await api.Register(Reg());

            var res = await api.Login(new ResearcherLoginDto { Email = "Ronat@UNBC.ca", Password = "password123" });

            var body = TestDb.Body(Assert.IsType<OkObjectResult>(res));
            Assert.Equal("ronat@unbc.ca", body.GetProperty("email").GetString());
        }

        [Fact]
        public async Task Login_fails_with_the_wrong_password()
        {
            using var db = TestDb.New();
            var api = new ResearcherController(db);
            await api.Register(Reg());

            var res = await api.Login(new ResearcherLoginDto { Email = "ronat@unbc.ca", Password = "wrongpass1" });

            Assert.IsType<UnauthorizedObjectResult>(res);
        }

        [Fact]
        public async Task Login_fails_for_an_unknown_email()
        {
            using var db = TestDb.New();
            var res = await new ResearcherController(db).Login(new ResearcherLoginDto { Email = "nobody@unbc.ca", Password = "password123" });

            Assert.IsType<UnauthorizedObjectResult>(res);
        }

        [Fact]
        public async Task GetById_never_returns_the_password_hash()
        {
            using var db = TestDb.New();
            var api = new ResearcherController(db);
            await api.Register(Reg());
            var id = db.Researchers.Single().Id;

            var body = TestDb.Body(await api.GetById(id));

            Assert.False(body.TryGetProperty("PasswordHash", out _));
            Assert.Equal("Ronat", body.GetProperty("FullName").GetString());
        }
    }
}
