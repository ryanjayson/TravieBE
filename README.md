# travaAPI - .NET 8 Starter

Projects:
- travaAPI.API (Web API)
- travaAPI.Core (Domain)
- travaAPI.Infrastructure (EF Core, Repositories, UnitOfWork)

How to use:
1. Open the folder in VS Code or Visual Studio.
2. Add the projects to a solution if desired:
   dotnet new sln -n travaAPI
   dotnet sln add travaAPI.Core/travaAPI.Core.csproj
   dotnet sln add travaAPI.Infrastructure/travaAPI.Infrastructure.csproj
   dotnet sln add travaAPI.API/travaAPI.API.csproj

3. Restore & run migrations:
   dotnet restore
   # from travaAPI.Infrastructure (or solution root) add migrations if needed:
   # dotnet ef migrations add Initial -p travaAPI.Infrastructure -s travaAPI.API
   # dotnet ef database update -p travaAPI.Infrastructure -s travaAPI.API

4. Run:
   cd travaAPI.API
   dotnet run

Default connection string uses LocalDB. Update appsettings.json as needed.
