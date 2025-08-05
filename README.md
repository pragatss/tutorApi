# TutorAPI

A comprehensive .NET Core Web API for the Tutor application, providing educational management functionality including user authentication, document management, AI-powered operations, calendar management, and chat functionality.

## Features

- **User Authentication & Authorization** (JWT-based)
- **Document Management** (CRUD operations with S3 storage)
- **Folder/Directory Management** 
- **AI-Powered Operations** (OpenAI integration for document processing)
- **Calendar & Event Management**
- **Chat Functionality** with AI tutor
- **File Upload/Download** with S3 integration
- **SQL Server with Entity Framework Core**

## Prerequisites

- .NET 8.0 SDK
- SQL Server or SQL Server LocalDB
- AWS Account (for S3 storage)
- OpenAI API Key

## Setup Instructions

### 1. Database Setup

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL Server connection string here"
  }
}
```

### 2. JWT Configuration

Update the JWT settings in `appsettings.json`:

```json
{
  "JWT": {
    "Secret": "YourSuperSecretKeyForJWTTokenGeneration",
    "Issuer": "TutorAPI",
    "Audience": "TutorAPIUsers",
    "ExpirationInHours": 24
  }
}
```

### 3. AWS S3 Configuration

Update AWS settings in `appsettings.json`:

```json
{
  "AWS": {
    "S3": {
      "BucketName": "your-s3-bucket-name",
      "Region": "your-aws-region"
    }
  }
}
```

Configure AWS credentials using one of these methods:
- AWS CLI: `aws configure`
- Environment variables: `AWS_ACCESS_KEY_ID` and `AWS_SECRET_ACCESS_KEY`
- IAM roles (for EC2/Lambda deployment)

### 4. OpenAI Configuration

Add your OpenAI API key to `appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key-here"
  }
}
```

### 5. Install Dependencies

```bash
dotnet restore
```

### 6. Run Database Migrations

```bash
dotnet ef database update
```

### 7. Run the Application

```bash
dotnet run
```

The API will be available at `https://localhost:7000` and `http://localhost:5000`.

## API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh JWT token
- `POST /api/auth/logout` - User logout

### Documents
- `GET /api/documents` - Get user documents
- `GET /api/documents/{id}` - Get specific document
- `POST /api/documents` - Create new document
- `PUT /api/documents/{id}` - Update document
- `DELETE /api/documents/{id}` - Delete document
- `POST /api/documents/upload` - Upload file
- `GET /api/documents/{id}/download` - Download file
- `POST /api/documents/move` - Move documents to folder

### Folders
- `GET /api/folders` - Get user folders
- `GET /api/folders/{id}` - Get specific folder
- `POST /api/folders` - Create new folder
- `PUT /api/folders/{id}` - Update folder
- `DELETE /api/folders/{id}` - Delete folder
- `GET /api/folders/tree` - Get folder tree structure

### Calendar
- `GET /api/calendar` - Get user events
- `GET /api/calendar/range` - Get events by date range
- `GET /api/calendar/{id}` - Get specific event
- `POST /api/calendar` - Create new event
- `PUT /api/calendar/{id}` - Update event
- `DELETE /api/calendar/{id}` - Delete event

### Chat
- `POST /api/chat` - Send chat message
- `GET /api/chat/conversations` - Get user conversations
- `GET /api/chat/conversations/{id}/messages` - Get conversation messages
- `DELETE /api/chat/conversations/{id}` - Delete conversation

### AI Operations
- `POST /api/ai/process-documents` - Process documents with AI
- `POST /api/ai/generate-review` - Generate review document from chat

## Architecture

The API follows Clean Architecture principles with the following layers:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic implementation
- **Data**: Entity Framework DbContext and database models
- **Models**: Entity models and DTOs
- **Mappings**: AutoMapper profiles for object mapping

## Authentication

The API uses JWT (JSON Web Tokens) for authentication. Include the token in the Authorization header:

```
Authorization: Bearer {your-jwt-token}
```

## Error Handling

The API returns consistent error responses:

```json
{
  "message": "Error description",
  "error": "Detailed error information (in development)"
}
```

## Development

### Adding New Features

1. Create/update models in `Models/`
2. Add service interfaces in `Services/Interfaces/`
3. Implement services in `Services/`
4. Create controllers in `Controllers/`
5. Update AutoMapper profiles in `Mappings/`
6. Run database migrations if needed

### Testing

The API includes Swagger documentation available at `/swagger` when running in development mode.

## Deployment

### Environment Variables

For production deployment, set these environment variables:
- `ConnectionStrings__DefaultConnection`
- `JWT__Secret`
- `AWS__S3__BucketName`
- `AWS__S3__Region`
- `OpenAI__ApiKey`

### Docker Support

You can containerize the application by creating a Dockerfile:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY TutorAPI.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TutorAPI.dll"]
```

## Security Considerations

- JWT secrets should be kept secure and rotated regularly
- Use HTTPS in production
- Implement rate limiting for API endpoints
- Validate and sanitize all input data
- Use parameterized queries (handled by Entity Framework)
- Implement proper CORS policies
- Regular security audits and updates

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.
