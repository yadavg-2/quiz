# quiz

Windows desktop MCQ practice app (WinUI 3 / .NET) — initial domain/core scaffolding.

## Projects

- **App.Core**: Domain models and service/repository interfaces based on the MCQ practice specification.
- **App.Infrastructure**: EF Core DbContext and repository implementations targeting SQLite.

## Next steps

- Add the WinUI 3 front end project and wire up dependency injection.
- Implement service layers (IUserService, IQuestionService, IExamService, etc.) using the repositories.
- Create EF Core migrations to materialize the schema in SQLite.
