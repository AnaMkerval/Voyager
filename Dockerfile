# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and all project files
COPY Voyage.API.sln .
COPY Voyage.API/Voyage.API.csproj Voyage.API/
COPY Voyage.Application/Voyage.Application.csproj Voyage.Application/
COPY Voyage.Domain/Voyage.Domain.csproj Voyage.Domain/
COPY Voyage.Persistance/Voyage.Persistance.csproj Voyage.Persistance/
COPY Voyage.Repositories/Voyage.Repositories.csproj Voyage.Repositories/

RUN dotnet restore Voyage.API.sln

# Copy everything else and publish
COPY . .
RUN dotnet publish Voyage.API/Voyage.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# RUNTIME STAGE
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000

ENV ASPNETCORE_URLS=http://0.0.0.0:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "Voyage.API.dll"]