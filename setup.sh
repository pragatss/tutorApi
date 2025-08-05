#!/bin/bash

# TutorAPI Setup Script

echo "Setting up TutorAPI..."

# Check if .NET 8 is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET 8 SDK is not installed. Please install it first."
    exit 1
fi

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore

# Check if SQL Server LocalDB is available
if command -v sqllocaldb &> /dev/null; then
    echo "Starting SQL Server LocalDB..."
    sqllocaldb start mssqllocaldb
fi

# Create and apply database migrations
echo "Creating database migrations..."
if [ ! -d "Migrations" ]; then
    dotnet ef migrations add InitialCreate
fi

echo "Applying database migrations..."
dotnet ef database update

echo "Setup complete! You can now run the API with 'dotnet run'"
echo ""
echo "Don't forget to:"
echo "1. Update your OpenAI API key in appsettings.json"
echo "2. Configure AWS credentials for S3 access"
echo "3. Update the JWT secret in production"
echo ""
echo "API will be available at:"
echo "- HTTPS: https://localhost:7000"
echo "- HTTP: https://localhost:5000"
echo "- Swagger: https://localhost:7000/swagger"
