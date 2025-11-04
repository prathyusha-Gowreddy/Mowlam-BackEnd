# Mowlam Backend - .NET Web API

Backend API for Mowlam application built with ASP.NET Core. User authentication and management without database connection.

## Project Structure

```
Mowlam-BackEnd/
├── Controllers/          # API Controllers
│   ├── AuthController.cs
│   └── UserController.cs
├── Models/              # Data Models
│   └── User.cs
├── Services/            # Business Logic Layer
│   └── UserService.cs
├── Data/                # JSON Data Storage
│   └── users.json
├── Program.cs           # Application Entry Point
├── MowlamBackend.csproj # Project File
└── appsettings.json     # Configuration
```

## Setup

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 / Visual Studio Code / Rider

### Installation

1. Restore packages:
```bash
dotnet restore
```

2. Build the project:
```bash
dotnet build
```

3. Run the application:
```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## API Endpoints

### Authentication

#### POST `/api/Auth/login`
Login endpoint to authenticate users.

**Request Body:**
```json
{
  "username": "Prathyusha_MLHC",
  "password": "MLHC@2025"
}
```

**Success Response (200):**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "id": 1,
    "username": "Prathyusha_MLHC",
    "role": "Facility Manager",
    "createdAt": "2025-01-01T00:00:00.000Z",
    "updatedAt": "2025-01-01T00:00:00.000Z"
  }
}
```

#### POST `/api/Auth/verify`
Verify user credentials.

**Request Body:**
```json
{
  "username": "Prathyusha_MLHC",
  "password": "MLHC@2025"
}
```

**Response (200):**
```json
{
  "isValid": true
}
```

### User Management

#### GET `/api/User`
Get all users.

**Response (200):**
```json
{
  "success": true,
  "data": [
    {
      "id": 1,
      "username": "Prathyusha_MLHC",
      "role": "Facility Manager",
      "createdAt": "2025-01-01T00:00:00.000Z",
      "updatedAt": "2025-01-01T00:00:00.000Z"
    }
  ],
  "count": 4
}
```

#### GET `/api/User/{id}`
Get user by ID.

#### GET `/api/User/role/{role}`
Get users by role (admin, user, moderator).

#### POST `/api/User`
Create new user.

**Request Body:**
```json
{
  "username": "NewUser_MLHC",
  "password": "MLHC@2025",
  "role": "user"
}
```

#### PUT `/api/User/{id}`
Update user.

**Request Body:**
```json
{
  "username": "UpdatedUser_MLHC",
  "password": "NewPassword@2025",
  "role": "moderator"
}
```

#### DELETE `/api/User/{id}`
Delete user.

## User Roles

- **admin**: Full access
- **moderator**: Moderate access
- **user**: Standard user access

## Data Storage

Users are stored in `Data/users.json` file. No database connection required. The file is automatically created and updated by the UserService.

## Usage in React

Example fetch call from your React application:

```javascript
const login = async (username, password) => {
  try {
    const response = await fetch('http://localhost:5000/api/Auth/login', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ username, password }),
    });
    
    const data = await response.json();
    
    if (data.success) {
      console.log('Login successful:', data.data);
      // Handle successful login
    } else {
      console.error('Login failed:', data.message);
      // Handle failed login
    }
  } catch (error) {
    console.error('Error:', error);
  }
};
```


