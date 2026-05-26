FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Companies.sln", "./"]
COPY ["Template.API/Template.API.csproj", "Template.API/"]
COPY ["Template.Infrastructure/Template.Infrastructure.csproj", "Template.Infrastructure/"]
COPY ["Template.Presentation/Template.Presentation.csproj", "Template.Presentation/"]
COPY ["Template.Services/Template.Services.csproj", "Template.Services/"]
COPY ["Template.Shared/Template.Shared.csproj", "Template.Shared/"]
COPY ["Domain.Contracts/Domain.Contracts.csproj", "Domain.Contracts/"]
COPY ["Domain.Models/Domain.Models.csproj", "Domain.Models/"]
COPY ["Service.Contracts/Service.Contracts.csproj", "Service.Contracts/"]
COPY ["Controller.Tests/Controller.Tests.csproj", "Controller.Tests/"]

RUN dotnet restore "Companies.sln"

COPY . .
RUN dotnet publish "Template.API/Template.API.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl --fail http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "Template.API.dll"]
