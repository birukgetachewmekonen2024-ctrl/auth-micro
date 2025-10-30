# gRPC API Documentation for Auth Service

## Overview

This document outlines the gRPC API contracts for the Auth Service, which provides authentication functionalities including user login, registration, two-factor authentication, and OTP verification. The service is designed to be secure and efficient, adhering to industry standards for mobile banking applications.

## Service Definition

The Auth Service exposes the following gRPC service:

### AuthService

```protobuf
service AuthService {
    rpc Register (RegisterRequest) returns (AuthResponse);
    rpc Login (LoginRequest) returns (AuthResponse);
    rpc VerifyOtp (VerifyOtpRequest) returns (AuthResponse);
    rpc RefreshToken (RefreshTokenRequest) returns (AuthResponse);
    rpc GetUserInfo (GetUserInfoRequest) returns (UserInfoResponse);
}
```

## Message Types

### RegisterRequest

```protobuf
message RegisterRequest {
    string username = 1;
    string password = 2;
    string email = 3;
}
```

### LoginRequest

```protobuf
message LoginRequest {
    string username = 1;
    string password = 2;
}
```

### VerifyOtpRequest

```protobuf
message VerifyOtpRequest {
    string username = 1;
    string otp = 2;
}
```

### RefreshTokenRequest

```protobuf
message RefreshTokenRequest {
    string refreshToken = 1;
}
```

### GetUserInfoRequest

```protobuf
message GetUserInfoRequest {
    string userId = 1;
}
```

### AuthResponse

```protobuf
message AuthResponse {
    string token = 1;
    string refreshToken = 2;
    string message = 3;
    bool success = 4;
}
```

### UserInfoResponse

```protobuf
message UserInfoResponse {
    string userId = 1;
    string username = 2;
    repeated string roles = 3;
}
```

## Security Considerations

- **JWT Authentication**: All requests to the AuthService must include a valid JWT token in the authorization header.
- **Two-Factor Authentication**: Users must complete OTP verification during the login process if two-factor authentication is enabled.
- **Rate Limiting**: Implement rate limiting on sensitive endpoints to prevent brute-force attacks.

## Inter-Service Communication

The Auth Service communicates with other microservices using gRPC, ensuring efficient and secure data exchange. Each service must implement proper authentication and authorization checks when interacting with the Auth Service.

## Conclusion

This document serves as a guide for developers integrating with the Auth Service. Ensure to follow the defined contracts and security measures to maintain the integrity and security of the authentication process.