
Copy

# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Voyager.csproj .
RUN dotnet restore Voyager.csproj
 
COPY . .
RUN dotnet publish Voyager.csproj \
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
 
ENTRYPOINT ["dotnet", "Voyager.dll"]