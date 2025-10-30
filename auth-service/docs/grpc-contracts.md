# gRPC Contracts for Authentication Service

This document outlines the gRPC service contracts used in the authentication module of the AuthService. The service facilitates secure communication between microservices and provides authentication functionalities, including user login, token generation, and two-factor authentication.

## Service Definition

```protobuf
syntax = "proto3";

option csharp_namespace = "AuthService.Api.Grpc";

package auth;

// The AuthService definition.
service AuthService {
    // User login request
    rpc Login (LoginRequest) returns (LoginResponse);
    
    // Token validation request
    rpc ValidateToken (TokenRequest) returns (TokenResponse);
    
    // Request for OTP generation
    rpc GenerateOtp (OtpRequest) returns (OtpResponse);
    
    // Verify OTP request
    rpc VerifyOtp (VerifyOtpRequest) returns (VerifyOtpResponse);
    
    // Get user information
    rpc GetUserInfo (UserInfoRequest) returns (UserInfoResponse);
}

// Request message for user login
message LoginRequest {
    string username = 1;
    string password = 2;
}

// Response message for user login
message LoginResponse {
    string token = 1;
    string refreshToken = 2;
}

// Request message for token validation
message TokenRequest {
    string token = 1;
}

// Response message for token validation
message TokenResponse {
    bool isValid = 1;
}

// Request message for OTP generation
message OtpRequest {
    string username = 1;
}

// Response message for OTP generation
message OtpResponse {
    bool success = 1;
}

// Request message for OTP verification
message VerifyOtpRequest {
    string username = 1;
    string otp = 2;
}

// Response message for OTP verification
message VerifyOtpResponse {
    bool isValid = 1;
}

// Request message for getting user information
message UserInfoRequest {
    string username = 1;
}

// Response message for user information
message UserInfoResponse {
    string username = 1;
    repeated string roles = 2;
}
```

## Communication Standards

- **Transport**: gRPC uses HTTP/2 for transport, providing features like multiplexing and flow control.
- **Serialization**: Protocol Buffers (protobuf) are used for efficient serialization of structured data.
- **Authentication**: JWT tokens are used for securing gRPC calls, ensuring that only authenticated users can access the service methods.

## Security Considerations

- All sensitive data, including passwords and tokens, should be transmitted over secure channels (TLS).
- Implement rate limiting and logging for all authentication requests to prevent abuse.
- Use two-factor authentication (2FA) to enhance security for user logins.

This document should be updated as the service evolves and new functionalities are added.