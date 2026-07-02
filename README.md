# CRN Product Management API

## Project Overview
CRN Product Management API is a .NET 8 Web API built using Clean Architecture.

## Architecture
- CRNProductManagement.API
- CRNProductManagement.Application
- CRNProductManagement.Infrastructure
- CRNProductManagement.Domain

## Technologies Used
- ASP.NET Core 8 Web API
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT Authentication
- FluentValidation
- AutoMapper
- Serilog
- Swagger

## Features
- Authentication
- Role-Based Authorization
- Product CRUD
- Pagination
- Search
- Sorting
- Validation
- Logging
- Exception Handling
- API Versioning

## Authentication APIs

### Register
POST /api/v1/Auth/register

### Login
POST /api/v1/Auth/login

## Product APIs

GET /api/v1/Product

GET /api/v1/Product/{id}

POST /api/v1/Product

PUT /api/v1/Product/{id}

DELETE /api/v1/Product/{id}

## Database Setup

Update connection string in appsettings.json

## Migration Commands

Add-Migration InitialCreate

Update-Database

## Swagger URL

https://localhost:7254/swagger

## Logging

Logs are stored inside Logs folder.

## Security

- JWT Authentication
- Admin/User Roles
- Refresh Token Support
