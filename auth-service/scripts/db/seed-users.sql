INSERT INTO Users (Id, Username, PasswordHash, Roles) VALUES
(1, 'admin', 'hashed_password_1', 'Admin'),
(2, 'user1', 'hashed_password_2', 'User'),
(3, 'user2', 'hashed_password_3', 'User');

INSERT INTO Roles (Id, Name) VALUES
(1, 'Admin'),
(2, 'User');

INSERT INTO OtpRecords (Id, UserId, Otp, ExpirationTime) VALUES
(1, 1, '123456', SYSDATE + INTERVAL '5' MINUTE),
(2, 2, '654321', SYSDATE + INTERVAL '5' MINUTE);