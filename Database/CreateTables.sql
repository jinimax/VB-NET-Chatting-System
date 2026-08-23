-- Create ChatSystemDB Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ChatSystemDB')
CREATE DATABASE ChatSystemDB;
GO

USE ChatSystemDB;
GO

-- Create Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FullName NVARCHAR(100),
    IsOnline BIT DEFAULT 0,
    Status NVARCHAR(50) DEFAULT 'Available',
    Avatar VARBINARY(MAX),
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLogin DATETIME,
    UpdatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Create ChatRooms Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChatRooms')
CREATE TABLE ChatRooms (
    ChatRoomId INT PRIMARY KEY IDENTITY(1,1),
    RoomName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    CreatorId INT NOT NULL,
    IsPrivate BIT DEFAULT 0,
    MaxMembers INT DEFAULT 100,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CreatorId) REFERENCES Users(UserId)
);
GO

-- Create ChatRoomMembers Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChatRoomMembers')
CREATE TABLE ChatRoomMembers (
    MemberId INT PRIMARY KEY IDENTITY(1,1),
    ChatRoomId INT NOT NULL,
    UserId INT NOT NULL,
    JoinedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ChatRoomId) REFERENCES ChatRooms(ChatRoomId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    UNIQUE (ChatRoomId, UserId)
);
GO

-- Create Messages Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Messages')
CREATE TABLE Messages (
    MessageId INT PRIMARY KEY IDENTITY(1,1),
    SenderId INT NOT NULL,
    RecipientId INT,
    ChatRoomId INT,
    Content NVARCHAR(MAX) NOT NULL,
    MessageType NVARCHAR(20) NOT NULL, -- 'private' or 'group'
    IsRead BIT DEFAULT 0,
    Timestamp DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (SenderId) REFERENCES Users(UserId),
    FOREIGN KEY (RecipientId) REFERENCES Users(UserId),
    FOREIGN KEY (ChatRoomId) REFERENCES ChatRooms(ChatRoomId)
);
GO

-- Create Indexes for performance
CREATE INDEX idx_Users_Username ON Users(Username);
CREATE INDEX idx_Users_Email ON Users(Email);
CREATE INDEX idx_Messages_SenderId ON Messages(SenderId);
CREATE INDEX idx_Messages_RecipientId ON Messages(RecipientId);
CREATE INDEX idx_Messages_ChatRoomId ON Messages(ChatRoomId);
CREATE INDEX idx_Messages_Timestamp ON Messages(Timestamp);
CREATE INDEX idx_ChatRoomMembers_UserId ON ChatRoomMembers(UserId);
CREATE INDEX idx_ChatRoomMembers_ChatRoomId ON ChatRoomMembers(ChatRoomId);
GO

PRINT 'Database creation script completed successfully!';
GO