# Authentication Module Architecture

## Overview
The Authentication Module is designed to provide secure authentication services for a microservices architecture, particularly for mobile banking applications. It leverages industry standards for security, including JWT authentication, two-factor authentication (2FA), and OTP verification. The module is built using .NET 8 and integrates with an Oracle database using Entity Framework Core.

## Key Components

### 1. **gRPC for Inter-Service Communication**
The module utilizes gRPC for efficient communication between microservices. The service definitions are specified in the `auth.proto` file, which outlines the RPC methods for authentication operations.

### 2. **JWT Authentication**
JSON Web Tokens (JWT) are used for stateless authentication. Upon successful login, a JWT is generated and returned to the client, which must include it in the Authorization header for subsequent requests.

### 3. **Oracle Database Integration**
The module integrates with an Oracle database using Entity Framework Core. The `AuthDbContext` class manages database interactions, and migrations are handled through EF Core to ensure the database schema is up-to-date.

### 4. **Serilog for Logging**
Serilog is configured for structured logging throughout the application. Logs are written to various sinks, allowing for easy monitoring and troubleshooting.

### 5. **Two-Factor Authentication (2FA)**
To enhance security, the module implements two-factor authentication. Users can enable 2FA, requiring them to provide an OTP sent to their registered mobile number or email during the login process.

### 6. **OTP Verification**
The `OtpProvider` class generates and validates OTPs. This process is crucial for the 2FA implementation, ensuring that only authorized users can access sensitive operations.

## Security Measures
- **Secure Communication**: All gRPC communications are secured using TLS to prevent eavesdropping and man-in-the-middle attacks.
- **Input Validation**: User inputs are validated to prevent common vulnerabilities such as SQL injection and cross-site scripting (XSS).
- **Rate Limiting**: API endpoints are protected with rate limiting to mitigate brute-force attacks on login and OTP verification.

## Kubernetes Deployment
The module is designed for deployment in a Kubernetes environment. The necessary configurations, including deployment, service, ingress, and secrets, are defined in the `deployments/k8s` directory. This ensures that the authentication service can scale and be managed effectively within a cloud-native architecture.

## Conclusion
The Authentication Module is a robust solution for managing user authentication in a microservices architecture. By adhering to industry standards and best practices, it provides a secure and efficient way to handle user identities and access control in mobile banking applications.