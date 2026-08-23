# VB.NET Chatting System

A comprehensive client-server chatting application built with VB.NET, featuring real-time messaging, user authentication, and chat room management.

## Features

✅ **Multi-Client Support** - Handle multiple simultaneous connections
✅ **User Authentication** - Secure login and registration with password hashing
✅ **Private Messaging** - One-on-one direct messages between users
✅ **Chat Rooms** - Create and join group chat rooms
✅ **Message History** - Persistent message storage in database
✅ **User Online Status** - Real-time user presence tracking
✅ **Encrypted Passwords** - SHA256 password hashing for security
✅ **Logging System** - Comprehensive server and client logging

## Project Structure

- **ChatServer** - TCP socket-based server application
- **ChatClient** - WinForms client GUI
- **ChatLibrary** - Shared models and protocols
- **Database** - SQL Server schema and scripts
- **Tests** - Unit tests for server and client

## Technology Stack

- **Language**: VB.NET (.NET Framework 4.7.2+)
- **UI Framework**: Windows Forms (WinForms)
- **Database**: SQL Server / SQL Server Express
- **Networking**: TCP Sockets
- **Security**: SHA256 Password Hashing
- **Serialization**: JSON

## Quick Start

### Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.7.2 or higher
- SQL Server or SQL Server Express

### Setup Instructions

1. **Clone the repository**
   ```bash
   git clone https://github.com/jinimax/VB-NET-Chatting-System.git
   cd VB-NET-Chatting-System
   ```

2. **Create the database**
   - Open SQL Server Management Studio
   - Execute the script: `Database/CreateTables.sql`
   - This creates the ChatSystemDB database with all required tables

3. **Configure connection string**
   - Update the connection string in `ChatServer/Config/Constants.vb`
   - Set your SQL Server connection details

4. **Build the solution**
   - Open `VB-NET-Chatting-System.sln` in Visual Studio
   - Build the entire solution (Ctrl+Shift+B)

5. **Run the server**
   - Set ChatServer as startup project
   - Press F5 to start the server
   - Server will listen on port 5000

6. **Run the client**
   - Open another instance of Visual Studio
   - Set ChatClient as startup project
   - Press F5 to start the client
   - Multiple clients can connect to the same server

## Database Schema

### Users Table
- Stores user account information
- Password stored as SHA256 hash
- Tracks online status and last login

### Messages Table
- Stores private and group messages
- Supports both direct and room messages
- Read status tracking

### ChatRooms Table
- Group chat room definitions
- Room creator and members
- Privacy settings and capacity limits

### ChatRoomMembers Table
- Maps users to chat rooms
- Tracks join dates

## Configuration

Server settings can be modified in `ChatServer/Config/Constants.vb`:

```vb
Public Const SERVER_PORT As Integer = 5000
Public Const MAX_CONNECTIONS As Integer = 100
Public Const BUFFER_SIZE As Integer = 4096
Public Const HEARTBEAT_INTERVAL As Integer = 30000
```

## Network Protocol

Messages are sent as JSON with the following structure:

```json
{
  "command": "LOGIN",
  "userId": 1,
  "username": "john_doe",
  "content": "message content",
  "timestamp": "2026-08-23 10:30:45"
}
```

## Available Commands

- **LOGIN** - Authenticate user
- **REGISTER** - Create new account
- **SEND_MESSAGE** - Send message
- **RECEIVE_MESSAGE** - Receive message
- **GET_USERS** - Get online users list
- **USER_STATUS** - Update user status
- **CREATE_ROOM** - Create chat room
- **JOIN_ROOM** - Join existing room
- **LEAVE_ROOM** - Leave room
- **LOGOUT** - Disconnect from server

## Logging

Server logs are saved to `Logs/` directory with format:
```
Logs/
  └── YYYY-MM-DD.log
```

Log entries include timestamps, log level (INFO, WARNING, ERROR), and messages.

## Security Considerations

⚠️ **Current Implementation**
- Passwords are hashed with SHA256
- No encryption for message transport (use TLS in production)
- Input validation on client and server side

📋 **Recommendations for Production**
- Implement TLS/SSL encryption
- Add JWT token-based authentication
- Implement rate limiting
- Add input sanitization
- Use parameterized SQL queries
- Implement comprehensive error handling

## API Documentation

See `Documentation/API.md` for detailed API endpoints and message formats.

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see LICENSE file for details.

## Support

For issues or questions:
- Open an issue on GitHub
- Check existing documentation
- Review code comments

## Roadmap

- [ ] File sharing support
- [ ] Voice/Video calling
- [ ] Message encryption
- [ ] User profiles with avatars
- [ ] Message reactions and emoji support
- [ ] Admin dashboard
- [ ] Mobile client
- [ ] Web client

## Authors

- **jinimax** - Initial development

## Changelog

### v1.0.0 (2026-08-23)
- Initial project setup
- Core server implementation
- Basic client UI
- Database schema
- Authentication system
