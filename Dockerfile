FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY WakeCommerce.sln .
COPY src/WakeCommerce.Domain/WakeCommerce.Domain.csproj src/WakeCommerce.Domain/
COPY src/WakeCommerce.Application/WakeCommerce.Application.csproj src/WakeCommerce.Application/
COPY src/WakeCommerce.Infrastructure/WakeCommerce.Infrastructure.csproj src/WakeCommerce.Infrastructure/
COPY src/WakeCommerce.API/WakeCommerce.API.csproj src/WakeCommerce.API/
COPY tests/WakeCommerce.UnitTests/WakeCommerce.UnitTests.csproj tests/WakeCommerce.UnitTests/
COPY tests/WakeCommerce.IntegrationTests/WakeCommerce.IntegrationTests.csproj tests/WakeCommerce.IntegrationTests/

RUN dotnet restore

COPY . .

RUN dotnet publish src/WakeCommerce.API/WakeCommerce.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WakeCommerce.API.dll"]
