# Use the official .NET 9.0 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["AS.TimeManager.Api/AS.TimeManager.Api.csproj", "AS.TimeManager.Api/"]

# Restore dependencies
RUN dotnet restore "AS.TimeManager.Api/AS.TimeManager.Api.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/AS.TimeManager.Api"
RUN dotnet build "AS.TimeManager.Api.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "AS.TimeManager.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the official .NET 9.0 runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create app user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published application
COPY --from=publish /app/publish .

# Create directory for SQLite database with proper permissions
USER root
RUN mkdir -p /app/data && chown -R appuser:appuser /app/data
USER appuser

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/timemanager.db"

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Start the application
ENTRYPOINT ["dotnet", "AS.TimeManager.Api.dll"]