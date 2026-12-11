# 1. Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CineBookApp.csproj", "./"]
RUN dotnet restore "./CineBookApp.csproj"

COPY . .
RUN dotnet publish "./CineBookApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Store SQLite database in a persistent directory (/data)
ENV ConnectionStrings__DefaultConnection="DataSource=/data/cinebook.db;Cache=Shared"
ENV ASPNETCORE_URLS="http://+:8080"

RUN mkdir -p /data
VOLUME ["/data"]

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "CineBookApp.dll"]