# 🍔 FoodHub

<div align="center">

**A Modern Food Delivery Platform with Multi-Platform Support**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![Flutter](https://img.shields.io/badge/Flutter-3.x-02569B?style=flat&logo=flutter)](https://flutter.dev/)
[![React](https://img.shields.io/badge/React-18.x-61DAFB?style=flat&logo=react)](https://reactjs.org/)
[![AWS](https://img.shields.io/badge/AWS-Cognito%20%7C%20S3-FF9900?style=flat&logo=amazon-aws)](https://aws.amazon.com/)
[![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?style=flat&logo=mysql)](https://www.mysql.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

[Features](#-features) • [Architecture](#-architecture) • [Quick Start](#-quick-start) • [Documentation](#-documentation) • [Contributing](#-contributing)

</div>

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Quick Start](#-quick-start)
- [API Documentation](#-api-documentation)
- [Deployment](#-deployment)
- [Contributing](#-contributing)
- [License](#-license)

---

## 🌟 Overview

FoodHub is a comprehensive food delivery platform built with modern technologies and clean architecture principles. It provides a seamless experience for customers to order food and for merchants to manage their restaurants, all powered by a robust backend API with cloud-native features.

### 🎯 Key Highlights

- **🔐 Secure Authentication** - AWS Cognito integration with JWT tokens
- **☁️ Cloud Storage** - All images stored in Amazon S3
- **🏗️ Clean Architecture** - Maintainable and scalable codebase
- **📱 Multi-Platform** - Mobile (Flutter), Web (React), and API
- **🎨 Role-Based Access** - Separate interfaces for Customers and Merchants
- **⚡ High Performance** - Built-in caching and optimized queries

---

## ✨ Features

### For Customers 👥

- 📝 User registration and authentication
- 👤 Profile management with photo upload
- 📍 Multiple delivery addresses
- 🍕 Browse restaurants and menus
- 🛒 Shopping cart and order placement
- 📱 Order tracking and history
- ⭐ Restaurant ratings and reviews

### For Merchants 🏪

- 🏢 Restaurant profile management
- 📸 Restaurant cover and profile photos
- 🍔 Product catalog management
- 🖼️ Multiple product images per item
- 🔔 Order notifications
- 📊 Sales analytics
- ⏰ Operating hours management

### Backend Features 🔧

- 🔑 AWS Cognito authentication
- 🗄️ MySQL database with EF Core
- 📦 S3 cloud storage for images
- 🚀 RESTful API design
- 💾 In-memory caching
- 📖 Swagger/OpenAPI documentation
- 🛡️ Role-based authorization
- 🔄 Repository and Unit of Work patterns

---

## 🏗️ Architecture

### System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      Client Applications                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   Flutter    │  │    React     │  │   Third      │      │
│  │   Mobile     │  │   WebApp     │  │  Party APIs  │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└──────────────────────┬───────────────────────────────────────┘
                       │ HTTPS/REST
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                      API Gateway (ASP.NET Core 9)            │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  Controllers: Auth, Customer, Merchant, Photos         │  │
│  │  Middleware: JWT Validation, Exception Handling        │  │
│  └────────────────────────────────────────────────────────┘  │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                  Application Layer (Services)                │
│  ┌──────────────────────────────────────────────────────┐    │
│  │  IAuthService, ICustomerService, IMerchantService    │    │
│  │  Business Logic & Validation                         │    │
│  │  DTOs: Request/Response Models                       │    │
│  └──────────────────────────────────────────────────────┘    │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│              Infrastructure Layer (Data & Services)          │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────┐  │
│  │  EF Core        │  │  AWS Services   │  │  Caching    │  │
│  │  Repository     │  │  - Cognito      │  │  Service    │  │
│  │  Unit of Work   │  │  - S3 Storage   │  │             │  │
│  └─────────────────┘  └─────────────────┘  └─────────────┘  │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                    Core/Domain Layer                         │
│  ┌──────────────────────────────────────────────────────┐    │
│  │  Entities: User, Customer, Restaurant, Product       │    │
│  │  Interfaces: IRepository<T>, IUnitOfWork             │    │
│  │  Domain Models & Business Rules                      │    │
│  └──────────────────────────────────────────────────────┘    │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                External Services & Storage                   │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │
│  │ AWS Cognito │  │   AWS S3    │  │   MySQL DB  │          │
│  │ User Pool   │  │   Bucket    │  │             │          │
│  └─────────────┘  └─────────────┘  └─────────────┘          │
└─────────────────────────────────────────────────────────────┘
```

### Clean Architecture Layers

**🎯 API Layer** - Controllers, DTOs, HTTP handling  
**⚙️ Application Layer** - Business logic, service interfaces  
**🔧 Infrastructure Layer** - Data access, external services  
**🎨 Core Layer** - Domain entities, business rules

---

## 🛠️ Tech Stack

### Backend
- **Framework:** ASP.NET Core 9
- **Language:** C# 12
- **ORM:** Entity Framework Core 8
- **Database:** MySQL 8.0
- **Authentication:** AWS Cognito
- **Storage:** Amazon S3
- **Caching:** In-Memory Cache (Redis-ready)
- **API Documentation:** Swagger/OpenAPI

### Mobile App
- **Framework:** Flutter 3.x
- **Language:** Dart
- **State Management:** Provider/Bloc
- **Platform:** iOS & Android

### Web App
- **Framework:** React 18
- **Language:** JavaScript/TypeScript
- **Styling:** CSS/Tailwind
- **Build Tool:** Vite/Webpack

### DevOps & Cloud
- **Cloud Provider:** AWS
- **CI/CD:** GitHub Actions (ready)
- **Container:** Docker (ready)
- **Version Control:** Git/GitHub

---

## 📁 Project Structure

```
foodhub/
│
├── 📱 MobileApp/                 # Flutter mobile application
│   ├── lib/
│   │   ├── models/              # Data models
│   │   ├── screens/             # UI screens
│   │   ├── services/            # API services
│   │   └── widgets/             # Reusable widgets
│   └── pubspec.yaml
│
├── 🌐 WebApp/                    # React web application
│   ├── src/
│   │   ├── components/          # React components
│   │   ├── pages/               # Page components
│   │   ├── services/            # API integration
│   │   └── utils/               # Utility functions
│   └── package.json
│
└── 🔧 Api/                       # ASP.NET Core backend
    ├── FoodHub.API/             # API project
    │   ├── Controllers/         # API endpoints
    │   ├── Middleware/          # Custom middleware
    │   └── Program.cs           # Application entry
    │
    ├── FoodHub.Application/     # Business logic
    │   ├── Abstractions/        # Service interfaces
    │   ├── Models/              # DTOs
    │   └── Services/            # Service implementations
    │
    ├── FoodHub.Infrastructure/  # Data & External services
    │   ├── Data/                # DbContext & Repositories
    │   ├── Implementations/     # Service implementations
    │   └── AWS/                 # AWS integration
    │
    └── FoodHub.Core/            # Domain layer
        └── Entities/            # Domain models
```

---

## 🚀 Quick Start

### Prerequisites

Before you begin, ensure you have the following installed:

- ✅ [.NET 9 SDK](https://dotnet.microsoft.com/download)
- ✅ [MySQL Server 8.0+](https://dev.mysql.com/downloads/)
- ✅ [Node.js 18+](https://nodejs.org/) (for WebApp)
- ✅ [Flutter 3.x](https://flutter.dev/docs/get-started/install) (for MobileApp)
- ✅ AWS Account with:
  - Cognito User Pool
  - S3 Bucket
  - IAM credentials

### 1️⃣ AWS Configuration

#### Setup Cognito User Pool

```bash
# 1. Create User Pool in AWS Console
# 2. Add custom attribute: custom:role (String)
# 3. Create App Client (no client secret)
# 4. Enable USER_PASSWORD_AUTH flow
# 5. Configure email verification
# 6. Note: User Pool ID, Client ID, Region
```

#### Setup S3 Bucket

```bash
# 1. Create S3 bucket: food-hub-images
# 2. Enable public read access
# 3. Configure CORS (see CORS configuration below)
# 4. Create IAM user with S3 permissions
# 5. Generate Access Key and Secret Key
```

**S3 CORS Configuration:**

```json
[
  {
    "AllowedHeaders": ["*"],
    "AllowedMethods": ["GET", "PUT", "POST", "DELETE"],
    "AllowedOrigins": ["*"],
    "ExposeHeaders": []
  }
]
```

### 2️⃣ Backend Setup

```bash
# Clone the repository
git clone https://github.com/a7med3yad/foodhub.git
cd foodhub/Api

# Configure appsettings.json
# Update: ConnectionStrings, Cognito, AWS sections

# Restore packages
dotnet restore

# Apply database migrations
cd FoodHub.API
dotnet ef database update

# Run the application
dotnet run

# API will be available at:
# - HTTP:  http://localhost:5000
# - HTTPS: https://localhost:5001
# - Swagger: https://localhost:5001/swagger
```

#### appsettings.json Configuration

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FoodHubDb;User=root;Password=YOUR_PASSWORD;"
  },
  "Cognito": {
    "Region": "us-east-1",
    "UserPoolId": "us-east-1_XXXXXXXXX",
    "ClientId": "your_cognito_client_id",
    "Authority": "https://cognito-idp.us-east-1.amazonaws.com/us-east-1_XXXXXXXXX"
  },
  "AWS": {
    "Region": "us-east-1",
    "BucketName": "food-hub-images",
    "AccessKey": "YOUR_AWS_ACCESS_KEY",
    "SecretKey": "YOUR_AWS_SECRET_KEY"
  }
}
```

> ⚠️ **Security Note:** Never commit credentials to Git. Use environment variables in production!

### 3️⃣ Web App Setup

```bash
cd WebApp

# Install dependencies
npm install

# Configure API endpoint
# Update .env or config file with API URL

# Run development server
npm run dev

# Build for production
npm run build
```

### 4️⃣ Mobile App Setup

```bash
cd MobileApp

# Get Flutter dependencies
flutter pub get

# Configure API endpoint
# Update lib/config/api_config.dart

# Run on emulator/device
flutter run

# Build for Android
flutter build apk

# Build for iOS
flutter build ios
```

---

## 📚 API Documentation

### Base URL

```
https://localhost:5001/api
```

### Authentication Flow

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant Cognito
    participant Database

    Client->>API: POST /api/auth/signup
    API->>Cognito: Create User
    Cognito-->>API: User Created
    API->>Database: Save User Record
    API-->>Client: Success + Confirmation Required

    Client->>API: POST /api/auth/confirm-signup
    API->>Cognito: Confirm Code
    Cognito-->>Client: Confirmed

    Client->>API: POST /api/auth/login
    API->>Cognito: Authenticate
    Cognito-->>API: ID Token + Access Token
    API-->>Client: Tokens + User Data
```

### Key Endpoints

#### 🔐 Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/signup` | Register new user |
| POST | `/api/auth/confirm-signup` | Confirm email |
| POST | `/api/auth/login` | User login |
| POST | `/api/auth/forgot-password` | Reset password |
| POST | `/api/auth/change-password` | Change password |

#### 👤 Customer Profile

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/CustomerProfile/get-customer-profile` | Get profile | Customer |
| PUT | `/api/CustomerProfile/update-profile` | Update profile | Customer |
| POST | `/api/CustomerProfile/upload-photo` | Upload photo | Customer |
| POST | `/api/CustomerProfile/add-address` | Add address | Customer |
| DELETE | `/api/CustomerProfile/delete-address/{id}` | Remove address | Customer |

#### 🏪 Merchant Profile

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/MerchantProfile/get-merchant-profile` | Get profile | Merchant |
| PUT | `/api/MerchantProfile/update-restaurant` | Update restaurant | Merchant |
| POST | `/api/MerchantProfile/upload-photo` | Upload profile photo | Merchant |
| POST | `/api/MerchantProfile/upload-restaurant-cover` | Upload cover | Merchant |

#### 📸 Photos

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/Photos/add-product-photos` | Upload product photos | Merchant |
| PUT | `/api/Photos/set-main/{photoId}` | Set main photo | Merchant |

### Example Requests

#### Sign Up

```bash
curl -X POST https://localhost:5001/api/auth/signup \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com",
    "password": "Test@1234",
    "role": "Customer"
  }'
```

#### Login

```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "Test@1234"
  }'
```

**Response:**
```json
{
  "accessToken": "eyJra...",
  "idToken": "eyJra...",
  "role": "Customer"
}
```

#### Get Customer Profile

```bash
curl -X GET https://localhost:5001/api/CustomerProfile/get-customer-profile \
  -H "Authorization: Bearer {idToken}"
```

#### Upload Profile Photo

```bash
curl -X POST https://localhost:5001/api/CustomerProfile/upload-photo \
  -H "Authorization: Bearer {idToken}" \
  -F "file=@profile.jpg"
```

### Authentication

All protected endpoints require JWT authentication:

```http
Authorization: Bearer {idToken}
```

**Important:** Use the `idToken` (not `accessToken`) returned from login.

---

## 🎨 User Roles

### Customer Role

- Browse restaurants and menus
- Place and track orders
- Manage profile and addresses
- Rate and review restaurants

### Merchant Role

- Manage restaurant information
- Add/edit menu items
- Upload product images
- View and manage orders

---

## 📦 Database Schema

### Core Entities

```sql
-- ApplicationUser (Identity)
Users
├── Id (PK)
├── Email
├── PhoneNumber
├── CognitoSub
├── RoleType (Customer/Merchant)
└── Timestamps

-- Customer Profile
Customers
├── UserId (PK, FK)
├── FirstName
├── LastName
├── Gender
├── DateOfBirth
└── User (Navigation)

-- Restaurant Profile
Restaurants
├── UserId (PK, FK)
├── RestaurantName
├── Description
├── ImageUrl (S3)
├── IsOpen
└── User (Navigation)

-- Products
Products
├── ProductId (PK)
├── RestaurantId (FK)
├── ProductName
├── Description
├── Price
└── ProductPhotos (Collection)

-- Addresses
Addresses
├── AddressId (PK)
├── UserId (FK)
├── Street
├── City
├── IsDefault
└── User (Navigation)

-- Photos
UserPhotos
├── UserId (PK, FK)
└── Url (S3)
