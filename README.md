# OTP-Based User Registration System

A full-stack web application that enables users to register and verify their accounts using Email OTP (One-Time Password) authentication. The project demonstrates frontend-backend integration, REST API development, database operations, and secure user verification workflows using ASP.NET Core Web API.

## Features

- User Registration
- Email OTP Generation & Verification
- OTP Expiry Validation
- Client-Side Form Validation
- RESTful API Architecture
- SQLite Database Integration
- Swagger API Documentation
- Error Handling & Input Validation

## Tech Stack

### Frontend
- HTML5
- CSS3
- JavaScript

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite

### Tools
- Visual Studio Code
- Postman
- Swagger
- Git & GitHub

## Project Workflow

1. User enters registration details.
2. Registration request is sent to the ASP.NET Core Web API.
3. Backend validates the request and generates an OTP.
4. OTP is sent to the user's email address.
5. OTP and expiry details are stored in the database.
6. User submits the received OTP.
7. Backend verifies the OTP and activates the account.

## API Endpoints

| Method | Endpoint | Description |
|----------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/send-otp` | Generate and send OTP |
| POST | `/api/auth/verify-otp` | Verify user OTP |

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/yourusername/otp-based-user-registration-system.git
```

### Restore Dependencies

```bash
dotnet restore
```

### Apply Database Migrations

```bash
dotnet ef database update
```

### Run the Application

```bash
dotnet run
```

### Access Swagger

```text
https://localhost:7201/swagger
```

## Learning Outcomes

- ASP.NET Core Web API Development
- Entity Framework Core
- SQLite Database Operations
- Frontend & Backend Integration
- RESTful API Design
- OTP-Based Authentication Flow
- Input Validation & Error Handling
- API Testing with Postman

## Future Enhancements

- JWT Authentication
- Password Hashing
- Login Functionality
- Forgot Password Module
- Resend OTP Feature
- Role-Based Authorization
- Angular Frontend Integration

## Author

**Shaik Lal Ahmed**

Computer Science Engineer | ASP.NET Core Developer
