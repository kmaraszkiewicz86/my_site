# Legacy application

This directory contains the previous version of the personal site. It is kept as a reference for the new static portfolio and for its existing CV and project data.

- `01-UI/`: Angular, Blazor and Xamarin user interfaces.
- `02-Services/`: ASP.NET Core API, domain, application and infrastructure projects.
- `03-Shared/`: shared .NET models and helpers.
- `04-Tests/`: API tests and benchmarks.
- `05-Data/`: historical SQL Server backup.
- `MySite.sln`: legacy .NET solution.
- `.gitlab-ci.yml` and `sonar-project.properties`: legacy CI and analysis configuration; they do not configure the new portfolio.

The legacy application uses a backend and SQL Server. Its configuration and backup may contain sensitive or outdated information; do not publish them as part of the static site. The new portfolio is being developed separately in `src/my-site-ui/` at the repository root.
