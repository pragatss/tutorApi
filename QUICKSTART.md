# TutorAPI Quick Start Guide

## Overview

Your TutorAPI has been completely updated to handle all the functionality from your Next.js UI application! Here's what's been implemented:

## 🚀 What's New

### Core Features Implemented:
1. **User Authentication & Management**
   - Registration and login with JWT tokens
   - User profile management
   - Secure password handling with ASP.NET Identity

2. **Document Management System**
   - CRUD operations for documents
   - File upload/download with AWS S3 integration
   - Document categorization and tagging
   - Full-text content storage

3. **Folder Management**
   - Hierarchical folder structure
   - Folder tree visualization
   - Document organization within folders

4. **AI-Powered Operations**
   - Document processing (summarize, extract key points, combine documents, generate questions)
   - Chat functionality with OpenAI integration
   - Review document generation from conversations

5. **Calendar & Event Management**
   - Create, read, update, delete calendar events
   - Event prioritization
   - Date range queries

6. **Chat System**
   - Real-time chat with AI tutor
   - Conversation persistence
   - Chat history with S3 backup

### Technical Implementation:
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT tokens with refresh capability
- **File Storage**: AWS S3 for documents and conversations
- **AI Integration**: OpenAI GPT-4 for chat and document processing
- **Validation**: FluentValidation for request validation
- **Error Handling**: Global exception handling
- **Architecture**: Clean Architecture with dependency injection

## 🛠️ Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- SQL Server or SQL Server LocalDB
- AWS Account with S3 access
- OpenAI API Key

### Quick Setup
1. **Run the setup script**:
   ```bash
   cd /Users/pragatwagle/Desktop/Projects/tutor/tutorapi
   ./setup.sh
   ```

2. **Configure your secrets**:
   Update `appsettings.json` with:
   - Your OpenAI API key
   - AWS credentials/S3 bucket
   - JWT secret (generate a secure one for production)
   - Database connection string

3. **Run the API**:
   ```bash
   dotnet run
   ```

### Configuration Files Created:
- `appsettings.json` - Main configuration
- `appsettings.Development.json` - Development overrides
- `docker-compose.yml` - Container orchestration
- `Dockerfile` - Container definition

## 📡 API Endpoints

### Authentication (`/api/auth`)
- `POST /register` - User registration
- `POST /login` - User login
- `POST /refresh` - Refresh JWT token
- `POST /logout` - User logout

### Documents (`/api/documents`)
- `GET /` - Get all user documents
- `GET /{id}` - Get specific document
- `POST /` - Create new document
- `PUT /{id}` - Update document
- `DELETE /{id}` - Delete document
- `POST /upload` - Upload file
- `GET /{id}/download` - Download file
- `POST /move` - Move documents to folders

### Folders (`/api/folders`)
- `GET /` - Get all folders
- `GET /{id}` - Get specific folder
- `POST /` - Create folder
- `PUT /{id}` - Update folder
- `DELETE /{id}` - Delete folder
- `GET /tree` - Get folder tree structure

### Calendar (`/api/calendar`)
- `GET /` - Get all events
- `GET /range` - Get events by date range
- `POST /` - Create event
- `PUT /{id}` - Update event
- `DELETE /{id}` - Delete event

### Chat (`/api/chat`)
- `POST /` - Send chat message
- `GET /conversations` - Get conversations
- `GET /conversations/{id}/messages` - Get messages
- `DELETE /conversations/{id}` - Delete conversation

### AI Operations (`/api/ai`)
- `POST /process-documents` - AI document processing
- `POST /generate-review` - Generate review from chat

## 🔐 Authentication

All endpoints (except auth) require JWT authentication:
```
Authorization: Bearer {your-jwt-token}
```

## 🗂️ Database Schema

The API creates these tables:
- `AspNetUsers` - User accounts
- `Documents` - Document metadata
- `Folders` - Folder structure
- `CalendarEvents` - Calendar events
- `ChatConversations` - Chat conversations
- `ChatMessages` - Individual messages

## ☁️ Cloud Storage

### S3 Structure:
```
your-bucket/
├── 2024/01/15/
│   ├── uuid-document.pdf
│   └── uuid-document.txt
└── conversations/
    └── conversation-uuid.json
```

## 🔧 Customization

### Adding New Features:
1. Create models in `Models/`
2. Add DTOs in `Models/DTOs/`
3. Create service interfaces in `Services/Interfaces/`
4. Implement services in `Services/`
5. Add controllers in `Controllers/`
6. Update AutoMapper profiles

### Environment Variables for Production:
```bash
ConnectionStrings__DefaultConnection="your-sql-connection"
JWT__Secret="your-super-secret-jwt-key"
AWS__S3__BucketName="your-s3-bucket"
AWS__S3__Region="your-aws-region"
OpenAI__ApiKey="your-openai-key"
```

## 🐳 Docker Deployment

### Using Docker Compose:
```bash
docker-compose up -d
```

This starts:
- TutorAPI on ports 5000/5001
- SQL Server on port 1433
- Redis (optional) on port 6379

## 🧪 Testing

Access the API documentation at:
- Development: `https://localhost:7000/swagger`
- Production: `https://your-domain.com/swagger`

## 🔄 Integration with Next.js App

Update your Next.js app to use the new API endpoints:

1. Change API base URL to your TutorAPI
2. Include JWT tokens in requests
3. Handle authentication state
4. Update data models to match API DTOs

Example fetch:
```javascript
const response = await fetch('https://localhost:7000/api/documents', {
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});
```

## 📈 Performance Considerations

- Entity Framework change tracking
- S3 presigned URLs for large files
- Database indexing on frequently queried fields
- JWT token expiration and refresh
- Connection pooling for database
- Async/await throughout

## 🛡️ Security Features

- JWT token authentication
- Password hashing with Identity
- SQL injection prevention (Entity Framework)
- CORS configuration
- HTTPS enforcement
- Input validation with FluentValidation
- Authorization checks per user

## 🚀 Next Steps

1. **Test the API** with Swagger or Postman
2. **Configure AWS S3** for file storage
3. **Add your OpenAI API key** for AI features
4. **Update your Next.js app** to use the new API
5. **Deploy to production** using Docker or Azure/AWS

The API is now fully functional and ready to support all the features in your tutor UI application!
