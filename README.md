# CrawlMe

A serverless Azure Functions application built with .NET 8 that provides web crawling capabilities and user management using Azure Table Storage.

## 🚀 Overview

CrawlMe is a .NET 8 isolated Azure Functions project that offers:
- **Web Content Extraction** - Crawl and extract HTML content from URLs using Playwright (headless Chromium) or HttpClient
- **User Management** - Full CRUD operations for users stored in Azure Table Storage
- **API Key Authentication** - Secure API access using user-based API keys
- **Comparison Mode** - Compare content extraction between Playwright and HttpClient

## 🏗️ Architecture

```
CrawlMe/
├── Controllers/           # Azure Function HTTP triggers
│   ├── GeneralController.cs    # Web crawling endpoints
│   └── UserController.cs       # User management endpoints
├── Models/
│   ├── Entities/              # Azure Table Storage entities
│   │   └── User.cs            # User table entity
│   ├── RequestDtos/           # Request data transfer objects
│   │   └── GeneralQueryParams.cs
│   └── ResponseDtos/          # Response data transfer objects
│       ├── BaseResponse.cs    # Generic response wrapper
│       └── UserResDto.cs      # User response DTO
├── Mappings/
│   └── UserProfile.cs         # AutoMapper configuration
├── Services/
│   ├── IServices/             # Service interfaces
│   │   ├── IGeneralService.cs
│   │   └── IUserServices.cs
│   ├── GeneralService.cs      # Web crawling logic
│   └── UserServices.cs        # User CRUD operations
├── StartUp/
│   ├── AppSetting.cs          # Configuration management
│   └── TableInitializer.cs    # Azure Table initialization
└── Program.cs                 # Application entry point
```

## 🛠️ Tech Stack

| Component | Technology |
|-----------|------------|
| **Runtime** | .NET 8 (Isolated Worker) |
| **Platform** | Azure Functions v4 |
| **Storage** | Azure Table Storage |
| **Web Crawling** | Microsoft Playwright (Chromium) |
| **HTTP Client** | System.Net.Http.HttpClient |
| **Mapping** | AutoMapper |
| **Logging/Monitoring** | Application Insights |
| **Containerization** | Docker |
| **Local Development** | Azurite (Azure Storage Emulator) |

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Functions Core Tools](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local) v4+
- [Docker](https://www.docker.com/) (for containerized deployment)
- [Azurite](https://github.com/Azure/Azurite) (for local development)
- [Playwright](https://playwright.dev/dotnet/) browsers (installed automatically on first run)

## ⚙️ Configuration

### Local Settings (`local.settings.json`)

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "ConnectionString": "AccountName=devstoreaccount1;AccountKey=<azurite-key>;DefaultEndpointsProtocol=http;BlobEndpoint=http://127.0.0.1:10000/devstoreaccount1;QueueEndpoint=http://127.0.0.1:10001/devstoreaccount1;TableEndpoint=http://127.0.0.1:10002/devstoreaccount1;"
  }
}
```

### Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `AzureWebJobsStorage` | Azure Storage connection string | Yes |
| `ConnectionString` | Azure Table Storage connection string | Yes |

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd CrawlMe
```

### 2. Start Azurite (Local Storage Emulator)

```bash
# Using Docker
docker run -p 10000:10000 -p 10001:10001 -p 10002:10002 mcr.microsoft.com/azure-storage/azurite

# Or install globally
npm install -g azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

### 3. Install Playwright Browsers

```bash
dotnet tool install --global Microsoft.Playwright.CLI
playwright install chromium
```

### 4. Run the Application

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run locally
func start --port 7259
```

The API will be available at `http://localhost:7259`

### 5. Run with Docker

```bash
# Build image
docker build -t crawlme .

# Run container
docker run -p 8080:8080 \
  -e AzureWebJobsStorage="<your-connection-string>" \
  -e ConnectionString="<your-connection-string>" \
  crawlme
```

## 📚 API Endpoints

### Web Crawling

#### Crawl a URL (Playwright)
```http
GET /api/CrawlMe?Url=https://example.com&APIKey=<user-id>
```

#### Crawl with Comparison (Playwright vs HttpClient)
```http
GET /api/CrawlMe?Url=https://example.com&APIKey=<user-id>&CompareWithHttpClient=true
```

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `Url` | string | Yes | The URL to crawl (must be HTTPS) |
| `APIKey` | string | Yes | User ID for authentication |
| `CompareWithHttpClient` | boolean | No | Compare Playwright vs HttpClient results |

**Response:**
```json
{
  "isSuccess": true,
  "message": "successfully extracted page content",
  "data": "<html>...</html>"
}
```

**Comparison Response:**
```json
{
  "isSuccess": true,
  "message": "successfully extracted page content",
  "data": {
    "playwrightContentLength": 12345,
    "httpClientContentLength": 12000,
    "content": {
      "playwrightResponse": "<html>...",
      "httpClientResponse": "<html>..."
    }
  }
}
```

### User Management

#### Get All Users
```http
GET /api/GetAllUsers
```

#### Get User by ID
```http
GET /api/GetUserById?id=<user-id>
```

#### Create User
```http
POST /api/AddUser
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "phoneNumber": "+1234567890"
}
```

#### Update User
```http
POST /api/UpdateUser?id=<user-id>
Content-Type: application/json

{
  "firstName": "Jane",
  "lastName": "Smith",
  "email": "jane@example.com",
  "phoneNumber": "+0987654321"
}
```

#### Delete User
```http
GET /api/RemoveUserById?id=<user-id>
```

**User Response Format:**
```json
{
  "isSuccess": true,
  "message": "",
  "data": {
    "userId": "guid",
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@example.com",
    "phoneNumber": "+1234567890"
  }
}
```

## 🔐 Authentication

The crawling endpoint uses **API Key authentication** via the `APIKey` query parameter. The API key corresponds to a User's `RowKey` (UserId) in Azure Table Storage.

1. Create a user via `POST /api/AddUser`
2. Use the returned `userId` as the `APIKey` parameter for crawling requests

## 🗄️ Data Model

### User Entity (Azure Table Storage)

| Property | Type | Description |
|----------|------|-------------|
| `PartitionKey` | string | User role (User = 2) |
| `RowKey` | string | Unique identifier (GUID) |
| `FirstName` | string | User's first name |
| `LastName` | string | User's last name |
| `Email` | string | User's email |
| `PhoneNumber` | string | User's phone number |
| `Password` | string | User's password (stored but not returned in DTO) |
| `Timestamp` | DateTimeOffset | Entity timestamp |
| `ETag` | ETag | Concurrency token |

## 🧪 Testing

### Manual Testing with curl

```bash
# Create a user
curl -X POST http://localhost:7259/api/AddUser \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Test","lastName":"User","email":"test@example.com","phoneNumber":"+1234567890"}'

# Crawl a page (use returned userId as APIKey)
curl "http://localhost:7259/api/CrawlMe?Url=https://example.com&APIKey=<user-id>"

# Compare extraction methods
curl "http://localhost:7259/api/CrawlMe?Url=https://example.com&APIKey=<user-id>&CompareWithHttpClient=true"
```

## 📦 Deployment

### Azure Functions

1. Create an Azure Function App (.NET 8 Isolated)
2. Configure Application Settings:
   - `AzureWebJobsStorage` - Storage account connection string
   - `ConnectionString` - Table Storage connection string
3. Deploy via:
   - Visual Studio / VS Code Azure Functions extension
   - Azure CLI: `func azure functionapp publish <app-name>`
   - GitHub Actions / Azure DevOps

### Docker

```bash
# Build and push to container registry
docker build -t <registry>/crawlme:latest .
docker push <registry>/crawlme:latest

# Deploy to Azure Container Apps or Azure Functions (container)
```

## 🔧 Project Structure Details

### Key Components

**GeneralService.cs** - Core crawling logic:
- Validates API key against user store
- Validates URL (must be HTTPS)
- Uses Playwright for JavaScript-rendered content
- Optional HttpClient comparison mode
- Configurable browser headers for realistic requests

**UserServices.cs** - User management:
- Full CRUD operations on Azure Table Storage
- AutoMapper for entity/DTO conversion
- Partition key based on UserRole enum

**TableInitializer.cs** - Startup initialization:
- Creates tables on application startup
- Runs as hosted service

## 📝 Notes

- **Playwright** runs in headless mode by default for serverless environments
- **HTTPS only** - HTTP URLs are rejected for security
- **Application Insights** integrated for monitoring and telemetry
- **AutoMapper** handles entity ↔ DTO transformations
- **Azurite** recommended for local development

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🔗 Related Links

- [Azure Functions .NET Isolated Worker Guide](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Playwright for .NET](https://playwright.dev/dotnet/)
- [Azure Table Storage](https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-overview)
- [AutoMapper Documentation](https://docs.automapper.org/)