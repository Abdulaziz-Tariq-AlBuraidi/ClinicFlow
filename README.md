# ClinicFlow

A full-stack clinic management system currently under development, designed to streamline clinical operations, appointment scheduling, and staff account management.

![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C#](https://img.shields.io/badge/Language-C%23-239120)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57)

## Engineering Progress

**Current milestone: Backend foundation implemented; full-stack expansion in progress.**

| Area | Current progress |
|---|---|
| REST API | Appointment and staff-account endpoints implemented |
| Authentication | ASP.NET Core Identity and JWT authentication implemented |
| Authorization | Role-based endpoint restrictions implemented; resource-level restrictions planned |
| Data layer | EF Core, SQLite, migrations and relational constraints implemented |
| Validation | Scheduling rules, input validation and profile photo validation implemented |
| API testing | Manual request collection available; automated tests planned |
| Frontend | React and TypeScript planned |
| Deployment | Docker, CI/CD and Azure planned |

### Engineering Highlights

- Controller, service and DTO separation for maintainable API development.
- Relational modeling of doctors, patients, appointments and staff accounts.
- Filtering and pagination for appointment queries.
- Profile photo upload, replacement, removal and validation.
- Local secret configuration and version-controlled database migrations.

This is a course-based learning and portfolio project, not a production clinical system. The milestones describe implementation progress, not a claim that all test scenarios have passed.

## Overview

ClinicFlow is a practical software engineering project built to apply and expand upon the knowledge and skills acquired during the ASP.NET Core Web API program at Tuwaiq Academy.

The project aims to provide a centralized platform for managing clinic operations through a RESTful backend and a modern web application.

## Project Objectives

- Build a maintainable full-stack application.
- Apply software engineering principles and best practices.
- Implement authentication and role-based authorization.
- Design relational databases and business workflows.
- Develop practical experience in testing, deployment, and cloud technologies.

## Current Features

### Authentication and Account Management

- ASP.NET Core Identity integration.
- JWT-based authentication.
- Role-based authorization.
- Staff account creation and deletion.
- Doctor account linking.
- Duplicate account prevention.
- Profile photo management.

### Appointment Management

- Create, retrieve, and update appointments.
- Appointment status management.
- Doctor and patient relationships.
- Advanced filtering.
- Pagination.
- Appointment date validation.
- Configurable scheduling rules.

### Database Management

- Entity Framework Core.
- SQLite relational database.
- Database migrations.
- Entity relationships and constraints.
- Initial data seeding.

### API Documentation and Testing

- OpenAPI documentation.
- Scalar API reference.
- a collection of manual API test requests.
- Authentication and authorization scenarios.
- Input validation scenarios.
- Profile photo upload and validation scenarios.

## Technology Stack

### Backend — Current

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application platform |
| ASP.NET Core Web API | RESTful API development |
| Entity Framework Core | Object-relational mapping |
| ASP.NET Core Identity | Identity management |
| JWT | Authentication |
| SQLite | Relational database |
| Scalar / OpenAPI | API documentation |
| SkiaSharp | Image validation |
| Git | Version control |

### Frontend — Planned

- React
- TypeScript
- Vite

### Infrastructure — Planned

- PostgreSQL
- Docker
- GitHub Actions
- Microsoft Azure

## System Roles

| Role | Responsibility |
|---|---|
| Administrator | Staff account management and clinic administration |
| Doctor | Patient appointments and clinical workflows |
| Front Office | Patient registration and appointment scheduling |

These roles represent the intended system responsibilities. Additional role-specific workflows and access restrictions are under development.

## Project Structure

```text
ClinicFlow/
├── backend/
│   ├── Assets/
│   ├── Controllers/
│   ├── DTOs/
│   ├── Helpers/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── TestFiles/
│   ├── ClinicFlow.csproj
│   ├── ClinicFlow.http
│   ├── Program.cs
│   └── appsettings.json
├── .gitignore
└── README.md
```

## API Endpoints

### Accounts

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/accounts/login | Authenticate an account |
| POST | /api/accounts/create | Create a staff account |
| DELETE | /api/accounts/{id} | Delete a staff account |
| GET | /api/accounts/{id}/photo | Retrieve a profile photo |
| PUT | /api/accounts/{id}/photo | Upload or replace a profile photo |
| DELETE | /api/accounts/{id}/photo | Remove a profile photo |

### Appointments

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/appointments | Retrieve appointments |
| GET | /api/appointments/{id} | Retrieve an appointment |
| POST | /api/appointments | Create an appointment |
| PATCH | /api/appointments/{id} | Update an appointment |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- Entity Framework Core CLI
- Visual Studio Code or Visual Studio

### Restore Dependencies

```bash
cd backend
dotnet restore
```

### Configure Local Secrets

Configure the following development settings using .NET User Secrets:

```bash
dotnet user-secrets set "Jwt:SigningKey" "YOUR_RANDOM_SECRET_KEY"
dotnet user-secrets set "SeedAdmin:Email" "admin@clinicflow.example"
dotnet user-secrets set "SeedAdmin:Password" "YOUR_STRONG_PASSWORD"
```

Replace the placeholders with secure local values. Use a cryptographically random signing key of at least 32 bytes for HS256.

Never commit credentials, signing keys, or local secrets to version control.

### Configure the Database

```bash
dotnet ef database update
```

### Run the Application

```bash
dotnet run
```

The development API is available at:

- API: http://localhost:5095
- Scalar: http://localhost:5095/scalar/v1
- OpenAPI: http://localhost:5095/openapi/v1.json

## API Testing

The `backend/ClinicFlow.http` file contains manual API test requests covering:

- Authentication
- Account management
- Appointment operations
- Input validation
- Filtering and pagination
- Database relationships
- Role-based authorization
- Token expiration
- Profile photo management

The requests can be executed using the REST Client extension in Visual Studio Code.

Configure the following local environment variables before running account-related tests:

- CLINICFLOW_ADMIN_PASSWORD
- CLINICFLOW_DOCTOR_PASSWORD
- CLINICFLOW_FRONT_OFFICE_PASSWORD
- CLINICFLOW_TEST_PASSWORD

Some requests depend on previous responses and existing test data.

## Development Roadmap

### Phase 1 — Backend Foundation

- [x] RESTful API
- [x] Database integration
- [x] Entity relationships
- [x] Authentication
- [x] Role-based authorization
- [x] Staff account creation and deletion
- [x] Profile photo management
- [x] Filtering and pagination
- [x] Manual API test collection

### Phase 2 — Backend Expansion

- [ ] Complete staff account management
- [ ] Doctor management
- [ ] Patient management
- [ ] Appointment scheduling rules
- [ ] Appointment ownership restrictions
- [ ] Clinical visit notes
- [ ] Refresh token authentication
- [ ] Improved error handling
- [ ] Automated testing

### Phase 3 — Frontend Development

- [ ] React and TypeScript application
- [ ] Authentication interface
- [ ] Administrator dashboard
- [ ] Doctor dashboard
- [ ] Front Office dashboard
- [ ] Responsive user interface

### Phase 4 — Infrastructure and Deployment

- [ ] PostgreSQL integration
- [ ] Docker containerization
- [ ] CI/CD pipeline
- [ ] Azure deployment
- [ ] Production security hardening

## Project Status

**Active Development**

The backend foundation is implemented. Additional business workflows, frontend development, automated testing, and production deployment are planned.

ClinicFlow is currently a learning and portfolio project and is not intended for production clinical use.

## Author

**Abdulaziz AlBuraidi**

Software Engineer | Full-Stack Developer

Focused on building maintainable applications using .NET, modern web technologies, and cloud infrastructure.