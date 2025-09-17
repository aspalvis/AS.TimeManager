# AS Time Manager

A comprehensive .NET 9 application for time tracking and project management, featuring both a RESTful Web API and an integrated Razor Pages web application. Built with Entity Framework Core, SQLite, and ASP.NET Core Identity for secure user authentication.

## 🌟 Features

### 🔐 User Authentication & Authorization

- User registration and login with cookie-based authentication for web UI
- JWT token authentication for API access
- Secure password requirements with lockout protection
- User profile management and password change functionality
- Multi-user support with complete data isolation

### 🕒 Time Tracking

- **Real-time Timer**: Start/stop timers with live duration updates
- **Manual Entries**: Create time entries with specific start/end times
- **Active Timer Management**: Only one timer can run at a time
- **Duration Calculations**: Automatic time calculations with live updates
- **Date Range Filtering**: Filter entries by custom date ranges
- **User-specific Data**: Each user sees only their own time entries

### 📊 Project Management

- **Project Organization**: Create and manage projects with colors and codes
- **Client Management**: Track client information and project codes
- **Budget Tracking**: Set estimated hours and hourly rates
- **Progress Monitoring**: Visual progress bars for estimated vs actual hours
- **Archive System**: Archive/unarchive projects instead of deletion
- **Project Filtering**: Search and filter projects by various criteria

### 🏷️ Categories & Organization

- **Predefined Categories**: Work, Personal, Learning, Break
- **Color-coded System**: Visual organization with custom colors
- **Category Analytics**: Time breakdown by category in reports

### 📈 Reporting & Analytics

- **Interactive Charts**: Daily hours, category breakdown, project distribution
- **Weekly Reports**: Visual representation of daily time tracking
- **Summary Statistics**: Total hours, averages, project counts
- **Detailed Breakdowns**: Category and project time analysis
- **Date Range Reports**: Custom period analysis
- **Export Ready**: Prepared for data export functionality

### 🖥️ Dual Interface

- **Web Application**: User-friendly Razor Pages interface
- **REST API**: Full API access for external integrations
- **Swagger Documentation**: Interactive API documentation at `/api-docs`
- **Responsive Design**: Works on desktop, tablet, and mobile devices

## 🛠️ Technology Stack

- **.NET 9**: Latest .NET framework with C# 13
- **ASP.NET Core**: Web framework with both MVC and API capabilities
- **Razor Pages**: Server-side rendered web interface
- **ASP.NET Core Identity**: Complete authentication and authorization system
- **Entity Framework Core**: Advanced ORM with code-first approach
- **SQLite**: Lightweight, file-based database
- **JWT Bearer Authentication**: Stateless API authentication
- **Bootstrap 5**: Modern, responsive UI framework
- **Font Awesome**: Comprehensive icon library
- **Chart.js**: Interactive charts and data visualization
- **Swagger/OpenAPI**: API documentation and testing

## 🏗️ Architecture

### Project Structure

```
AS.TimeManager.Api/
├── Controllers/              # API controllers
│   ├── AuthController.cs              # Authentication API
│   ├── ApiTimeEntriesController.cs    # Time entries API
│   ├── ApiProjectsController.cs       # Projects API
│   ├── WebTimeEntriesController.cs    # Web app endpoints
│   └── WebProjectsController.cs       # Web app endpoints
├── Pages/                   # Razor Pages
│   ├── Account/                       # Authentication pages
│   │   ├── Login.cshtml/.cs          # Login page
│   │   ├── Register.cshtml/.cs       # Registration page
│   │   └── Logout.cshtml.cs          # Logout handler
│   ├── Dashboard.cshtml/.cs          # Main dashboard
│   ├── TimeEntries.cshtml/.cs        # Time management
│   ├── Projects.cshtml/.cs           # Project management
│   ├── Reports.cshtml/.cs            # Analytics and reports
│   └── Shared/                       # Layout and components
├── Data/                    # Data access layer
│   └── TimeManagerDbContext.cs
├── Models/                  # Domain entities
│   ├── ApplicationUser.cs            # Custom Identity user
│   ├── BaseEntity.cs                 # Base entity class
│   ├── TimeEntry.cs                  # Time entry entity
│   ├── Project.cs                    # Project entity
│   └── Category.cs                   # Category entity
├── DTOs/                    # Data transfer objects
│   ├── AuthDtos.cs                   # Authentication DTOs
│   ├── TimeEntryDtos.cs              # Time entry DTOs
│   ├── ProjectDtos.cs                # Project DTOs
│   └── CategoryDtos.cs               # Category DTOs
├── Services/                # Business logic layer
│   ├── AuthService.cs                # Authentication service
│   ├── JwtService.cs                 # JWT token service
│   ├── TimeEntryService.cs           # Time entry service
│   └── ProjectService.cs             # Project service
├── wwwroot/                 # Static files
│   ├── css/site.css                  # Custom styles
│   └── js/site.js                    # JavaScript utilities
└── Program.cs               # Application startup
```

### Database Schema

#### ApplicationUser (extends IdentityUser)

- Standard Identity fields (Id, Email, UserName, etc.)
- FirstName, LastName (optional)
- CreatedAt, UpdatedAt, IsActive
- Navigation properties to TimeEntries and Projects

#### TimeEntry

- Id, Title, Description
- StartTime, EndTime (nullable for active timers)
- Category, IsActive
- ProjectId (FK, nullable), UserId (FK, required)
- Automatic duration calculation

#### Project

- Id, Name, Description, Color
- IsActive, IsArchived
- StartDate, EndDate (nullable)
- ClientName, ProjectCode (optional)
- EstimatedHours, HourlyRate (nullable)
- UserId (FK, required)

#### Category (Global)

- Id, Name, Description, Color
- Shared across all users

## 🚀 Getting Started

### Prerequisites

- **.NET 9 SDK** or later (for local development)
- **Docker and Docker Compose** (for containerized deployment)
- Modern web browser

### 🐳 Running with Docker (Recommended)

1. **Clone and navigate to the project**:

   ```bash
   git clone <repository-url>
   cd AS.TimeManager
   ```

2. **Build and run with Docker Compose**:

   ```bash
   # For development
   docker-compose up --build

   # For production with nginx reverse proxy
   docker-compose --profile production up --build
   ```

3. **Access the application**:
   - **Web App**: `http://localhost:8080` (redirects to Dashboard)
   - **API Docs**: `http://localhost:8080/api-docs` (Swagger UI)
   - **With nginx** (production profile): `http://localhost`

### 🔧 Local Development

1. **Clone and navigate to the project**:

   ```bash
   git clone <repository-url>
   cd AS.TimeManager/AS.TimeManager.Api
   ```

2. **Restore dependencies**:

   ```bash
   dotnet restore
   ```

3. **Run the application**:

   ```bash
   dotnet run
   ```

4. **Access the application**:
   - **Web App**: `https://localhost:7149` (redirects to Dashboard)
   - **API Docs**: `https://localhost:7149/api-docs` (Swagger UI)

### First Steps

1. **Register a new account** at `/Account/Register`
2. **Login** and access the Dashboard
3. **Create your first project** (optional but recommended)
4. **Start tracking time** using the timer or manual entries
5. **View reports** to analyze your time usage

## ⚙️ Configuration

### Database Configuration

The application uses SQLite by default. The database file `timemanager.db` is created automatically in the project root.

### JWT Configuration (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=timemanager.db"
  },
  "JwtSettings": {
    "SecretKey": "YourVeryLongSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "AS.TimeManager.Api",
    "Audience": "AS.TimeManager.Api",
    "ExpirationMinutes": 60
  }
}
```

**⚠️ Security Note**: Change the JWT secret key to a strong, unique value in production and store it securely.

### Authentication Policies

- **WebPolicy**: Cookie-based authentication for Razor Pages
- **ApiPolicy**: JWT token authentication for API endpoints

## 🐳 Docker Configuration

### Dockerfile Features

- **Multi-stage build** for optimized image size (based on .NET 9)
- **Security**: Non-root user execution
- **Health checks**: Built-in health monitoring endpoint
- **Persistent storage**: Volume mount for SQLite database
- **Environment ready**: Configurable via environment variables

### Docker Compose Services

#### Development Setup

```bash
# Start development environment
docker-compose up --build

# Start with development overrides (hot reload)
docker-compose -f docker-compose.yml -f docker-compose.override.yml up
```

#### Production Setup

```bash
# Start with nginx reverse proxy
docker-compose --profile production up --build
```

**Services included:**

- **timemanager-api**: Main application container
- **nginx**: Reverse proxy with security headers (production profile)
- **timemanager-data**: Named volume for database persistence

### Environment Variables

| Variable                               | Description             | Default                                | Required |
| -------------------------------------- | ----------------------- | -------------------------------------- | -------- |
| `ASPNETCORE_ENVIRONMENT`               | Application environment | `Production`                           | No       |
| `ASPNETCORE_URLS`                      | URLs to bind to         | `http://+:8080`                        | No       |
| `ConnectionStrings__DefaultConnection` | Database connection     | `Data Source=/app/data/timemanager.db` | No       |
| `JwtSettings__SecretKey`               | JWT signing key         | (see config)                           | Yes      |
| `JwtSettings__Issuer`                  | JWT issuer              | `AS.TimeManager.Api`                   | No       |
| `JwtSettings__Audience`                | JWT audience            | `AS.TimeManager.Api`                   | No       |
| `JwtSettings__ExpirationMinutes`       | Token lifetime          | `60`                                   | No       |

### Docker Commands

#### Building and Running

```bash
# Build the image
docker build -t timemanager .

# Run the container
docker run -p 8080:8080 -v timemanager-data:/app/data timemanager

# View logs
docker-compose logs timemanager-api

# Follow logs in real-time
docker-compose logs -f timemanager-api
```

#### Database Management

```bash
# Access container for database operations
docker-compose exec timemanager-api bash

# Backup database
docker-compose exec timemanager-api cp /app/data/timemanager.db /app/data/backup.db

# View database volume
docker volume inspect timemanager_timemanager-data
```

### Health Monitoring

The application includes a health check endpoint at `/health` that returns:

```json
{
  "status": "healthy",
  "timestamp": "2025-09-17T10:30:00Z"
}
```

### Security in Docker

- Application runs as non-root user (`appuser`)
- Database stored in persistent volume with proper permissions
- Nginx reverse proxy provides additional security headers
- Environment variables for sensitive configuration

## 📱 User Interface

### Dashboard

- Real-time statistics (today, week, month)
- Active timer display with live updates
- Recent time entries overview
- Project summaries
- Quick access to start/stop timers

### Time Entries Management

- Complete CRUD operations
- Timer functionality (start/stop)
- Manual time entry creation
- Filtering by project and date
- Real-time duration updates

### Project Management

- Visual project cards with progress indicators
- Color-coded organization
- Client and budget information
- Archive/unarchive functionality
- Search and filtering capabilities

### Reports & Analytics

- Interactive charts (Chart.js)
- Weekly time distribution
- Category and project breakdowns
- Date range analysis
- Export-ready data views

## 🔌 API Usage

### Authentication Flow

1. **Register**: `POST /api/auth/register`
2. **Login**: `POST /api/auth/login` (returns JWT token)
3. **Use Token**: Include `Authorization: Bearer {token}` in API requests

### Core Endpoints

#### Authentication

```http
POST /api/auth/register
POST /api/auth/login
GET /api/auth/me
PUT /api/auth/me
POST /api/auth/change-password
```

#### Time Entries

```http
GET /api/apitimeentries
POST /api/apitimeentries/start
POST /api/apitimeentries/{id}/stop
GET /api/apitimeentries/active
GET /api/apitimeentries/range?startDate={date}&endDate={date}
```

#### Projects

```http
GET /api/apiprojects
POST /api/apiprojects
PUT /api/apiprojects/{id}
POST /api/apiprojects/{id}/archive
DELETE /api/apiprojects/{id}
```

### Example Usage

#### Start a Timer

```http
POST /api/apitimeentries/start
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "title": "Working on new feature",
  "description": "Implementing user authentication",
  "category": "Work",
  "projectId": 1
}
```

#### Create a Project

```http
POST /api/apiprojects
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "name": "Client Website",
  "description": "E-commerce website development",
  "color": "#3b82f6",
  "clientName": "ABC Company",
  "estimatedHours": 120,
  "hourlyRate": 75.00
}
```

## 🔒 Security Features

### Authentication & Authorization

- **Secure Passwords**: Enforced complexity requirements
- **Account Lockout**: Protection against brute force attacks
- **Data Isolation**: Users can only access their own data
- **Session Management**: Configurable session timeouts
- **JWT Security**: Stateless API authentication

### Data Protection

- **Input Validation**: Comprehensive model validation
- **SQL Injection Prevention**: Entity Framework parameterized queries
- **XSS Protection**: Razor Pages built-in encoding
- **CSRF Protection**: Anti-forgery tokens where needed

## 🧪 Testing

The project includes a comprehensive HTTP test file (`AS.TimeManager.Api.http`) with examples for:

- User registration and authentication
- Time tracking operations
- Project management
- All API endpoints

## 🚀 Deployment

### Docker Deployment (Recommended)

#### Development Environment

```bash
# Clone and start development environment
git clone <repository-url>
cd AS.TimeManager
docker-compose up --build
```

#### Production Environment

```bash
# Production deployment with nginx
docker-compose --profile production up -d --build

# Or with custom environment variables
docker-compose up -d --build -e ASPNETCORE_ENVIRONMENT=Production
```

#### Container Health Monitoring

```bash
# Check container health
docker-compose ps

# View health check logs
docker-compose logs timemanager-api | grep health
```

### Traditional Deployment

#### Development

```bash
dotnet run --environment Development
```

#### Production Build

```bash
dotnet publish -c Release -o ./publish
```

### Database Considerations

- **Development**: SQLite file database (included)
- **Docker**: SQLite with persistent volume storage
- **Production**: Consider migrating to SQL Server/PostgreSQL for scale
- **Migrations**: Automatically applied on container startup

### Deployment Checklist

- [ ] Update JWT secret key for production
- [ ] Configure proper connection strings
- [ ] Set up SSL certificates (if not using nginx proxy)
- [ ] Configure backup strategy for database volume
- [ ] Set up monitoring and logging
- [ ] Configure environment-specific settings

## 🔮 Future Enhancements

### Planned Features

- **Advanced Reporting**: PDF export, email reports
- **Team Collaboration**: Multi-user workspaces
- **Mobile App**: Native mobile applications
- **Integrations**: Jira, Trello, GitHub integration
- **Advanced Analytics**: AI-powered insights
- **Time Goals**: Daily/weekly targets and notifications
- **Offline Support**: PWA with offline capabilities

### Technical Improvements

- **Caching**: Redis integration for performance
- **Real-time Updates**: SignalR for live collaboration
- **Background Jobs**: Automated reporting and cleanup
- **Advanced Security**: Two-factor authentication, OAuth providers
- **Microservices**: Service decomposition for scalability

## 📄 License

This project is part of a personal portfolio and is provided as-is for educational and demonstration purposes.

## 🤝 Contributing

This is a personal project, but feedback and suggestions are welcome through issues and discussions.

---

**Built with ❤️ using .NET 9, Entity Framework Core, and modern web technologies.**
