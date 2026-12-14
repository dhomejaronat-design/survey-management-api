# Survey Management API

A survey app with a C# and ASP.NET Core 8 REST API and a React + TypeScript front end. Researchers create surveys, share a link, collect responses and see the results.

**Stack:** C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, MySQL, BCrypt, xUnit, React, TypeScript, Vite, GitHub Actions

![Results page](docs/app-results.png)

## What it does

- **Researchers** sign up and log in. Passwords are hashed with BCrypt and never returned by the API.
- **Surveys** hold ordered questions. A question can be multiple choice, yes/no, rating (1 to 5) or free text, and can be marked required.
- **Participants** open a share link and fill in the survey. The API rejects a response that skips a required question or answers a question from a different survey, and nothing is saved when it does.
- **Results** show total responses, completion rate and average rating, plus vote counts per option, the average score for rating questions and every text answer.

## Project layout

```
SurveyAPI/         ASP.NET Core 8 Web API (controllers, DTOs, EF Core models)
SurveyAPI.Tests/   27 xUnit tests against an in-memory database
survey-frontend/   React + TypeScript app built with Vite
docs/              screenshots
```

## API

24 endpoints across 6 controllers:

| Controller | Endpoints |
|---|---|
| Researcher | register, log in, get by id |
| Survey | create, list, get, update, delete, list by researcher, get a full survey with its questions and options |
| Question | create, list by survey, get, update, delete |
| QuestionOption | create, list by question, update, delete |
| Response | submit, list by survey, get one with its answers |
| Analytics | survey summary, per-question results |

Six tables mapped with Entity Framework Core:

```
Researcher 1──* Survey 1──* Question 1──* QuestionOption
                  │
                  └──* Response 1──* Answer ──> Question (and optionally QuestionOption)
```

Requests come in as DTOs (`SurveyAPI/DTOs/`), kept separate from the database models (`SurveyAPI/Models/`).

## Tests

The 27 tests cover sign-up and login (hashing, wrong password, duplicate email), survey and question CRUD, response checks (required answers, answers from another survey, nothing saved on a bad request) and the analytics numbers. They run on every push with GitHub Actions, which also builds the front end.

```bash
dotnet test
```

## Run it

You need the .NET 8 SDK, Node.js 20+ and a MySQL server.

**API**

1. Create an empty database called `SurveyDB`.
2. In `SurveyAPI/appsettings.json`, replace `YOUR_PASSWORD` in `DefaultConnection` with your MySQL password.
3. Create the tables and start the API:

```bash
cd SurveyAPI
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger UI is at `http://localhost:5154/swagger`.

**Front end**

```bash
cd survey-frontend
npm install
npm run dev
```

Open `http://localhost:5173`. To point it at a different API address, set `VITE_API_URL`.

## Screenshots

| | |
|---|---|
| ![My surveys](docs/app-dashboard.png) | ![Survey editor](docs/app-editor.png) |
| ![Taking a survey](docs/app-take-survey.png) | ![Log in](docs/app-login.png) |

Swagger UI for the API:

![Analytics, Question and QuestionOption endpoints](docs/swagger-1.png)
![Researcher, Response and Survey endpoints](docs/swagger-2.png)

## What I'd add next

- JWT tokens on login so each endpoint checks who is calling
- Only let a researcher edit or delete their own surveys
