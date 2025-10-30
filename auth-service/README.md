# Authentication Service

## Overview
The Authentication Service is a microservice built using .NET 8 that provides secure authentication and authorization functionalities for mobile banking applications. It utilizes gRPC for inter-service communication, JWT for token-based authentication, and integrates with an Oracle database using Entity Framework Core. The service is designed to adhere to industry standards for security and communication, including two-factor authentication and OTP verification.

## Features
- **gRPC Communication**: Efficient inter-service communication using gRPC.
- **JWT Authentication**: Secure token-based authentication for users.
- **Oracle Database Integration**: Utilizes Entity Framework Core for ORM with Oracle database.
- **Two-Factor Authentication**: Supports two-factor authentication for enhanced security.
- **OTP Verification**: Implements One-Time Password (OTP) verification for user authentication.
- **Serilog Logging**: Comprehensive logging using Serilog for monitoring and debugging.

## Project Structure
The project is organized into several layers:
- **Api Layer**: Contains the API controllers and gRPC service definitions.
- **Core Layer**: Contains the business logic, models, DTOs, and interfaces.
- **Infrastructure Layer**: Handles database context, repositories, and Oracle configurations.
- **Identity Layer**: Manages JWT token generation and two-factor authentication services.
- **Tests**: Contains unit tests for the service.

## Configuration
The service configuration is managed through the following files:
- `appsettings.json`: Main configuration file for connection strings and logging settings.
- `appsettings.Development.json`: Development-specific settings.
- `serilog.json`: Configuration for Serilog logging.

## Deployment
The service is designed for deployment in a Kubernetes environment. The necessary Kubernetes manifests are located in the `deployments/k8s` directory, including:
- Deployment configuration
- Service configuration
- Ingress configuration
- ConfigMap and Secrets for sensitive data

## Database
The Oracle database schema is initialized and seeded using SQL scripts located in the `scripts/db` directory. Migrations are managed through Entity Framework Core.

## Documentation
Additional documentation is available in the `docs` directory, covering:
- Architecture overview
- Security measures
- gRPC API contracts

## Getting Started
To get started with the Authentication Service:
1. Clone the repository.
2. Configure the database connection in `appsettings.json`.
3. Run the database migrations using the provided scripts.
4. Start the service using the provided Dockerfile or directly from the .NET CLI.

## Contributing
Contributions are welcome! Please submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for more details.