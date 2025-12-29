FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all source code (Docker will cache layers efficiently)
COPY src/Company.Employees.Domain/. src/Company.Employees.Domain/
COPY src/Company.Employees.Application/. src/Company.Employees.Application/
COPY src/Company.Employees.Infrastructure/. src/Company.Employees.Infrastructure/
COPY src/Company.Employees.Api/. src/Company.Employees.Api/

# Restore and build
WORKDIR /src/src/Company.Employees.Api
RUN dotnet restore Company.Employees.Api.csproj && \
    dotnet build Company.Employees.Api.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish Company.Employees.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Company.Employees.Api.dll"]

