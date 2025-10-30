#!/bin/bash

set -e

# Run database migrations
echo "Running database migrations..."
/scripts/migrate.sh

# Start the application
echo "Starting the AuthService API..."
dotnet /src/AuthService.Api/AuthService.Api.dll