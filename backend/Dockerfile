FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/AiSprintManager.Domain/AiSprintManager.Domain.csproj src/AiSprintManager.Domain/
COPY src/AiSprintManager.Application/AiSprintManager.Application.csproj src/AiSprintManager.Application/
COPY src/AiSprintManager.Infrastructure/AiSprintManager.Infrastructure.csproj src/AiSprintManager.Infrastructure/
COPY src/AiSprintManager.Api/AiSprintManager.Api.csproj src/AiSprintManager.Api/

RUN dotnet restore src/AiSprintManager.Api/AiSprintManager.Api.csproj

COPY src/ src/
RUN dotnet publish src/AiSprintManager.Api/AiSprintManager.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AiSprintManager.Api.dll"]
