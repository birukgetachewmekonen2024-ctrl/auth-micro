#!/bin/bash

set -e

# Run database migrations
echo "Running database migrations..."
dotnet ef database update --project ../AuthService.Infrastructure/AuthService.Infrastructure.csproj --startup-project ../AuthService.Api/AuthService.Api.csproj

echo "Database migrations completed."