# Food-Hub Backend - Complete Documentation

> A comprehensive ASP.NET Core 9 food delivery backend with AWS Cognito authentication, S3 image storage, clean architecture, and role-based authorization.

## Table of Contents

1. [Overview](#overview)
2. [Quick Start](#quick-start)
3. [Architecture](#architecture)
4. [AWS S3 Image Storage](#aws-s3-image-storage)
5. [API Reference](#api-reference)
6. [Authentication & Authorization](#authentication--authorization)
7. [Database Schema](#database-schema)
8. [Deployment](#deployment)
9. [Troubleshooting](#troubleshooting)

---

## Overview

Food-Hub is a clean architecture ASP.NET Core backend for a food delivery platform supporting:

- **Two User Types**: Customers and Merchants (restaurants)
- **AWS Cognito Authentication**: Secure JWT-based authentication
- **AWS S3 Image Storage**: All images stored in S3 (profiles, restaurant covers, product photos)
- **Role-Based Authorization**: Separate policies for Customer and Merchant endpoints
- **Caching Layer**: Redis-compatible in-memory caching for performance
- **Clean Architecture**: Separated into Core, Application, Infrastructure, and API layers

### Tech Stack

- **Framework**: ASP.NET Core 9
- **Database**: MySQL with Entity Framework Core
- **Authentication**: AWS Cognito
- **File Storage**: AWS S3
- **Caching**: IMemoryCache (Redis-ready)
- **ORM**: Entity Framework Core with Repository & Unit of Work patterns

---

## Quick Start

### Prerequisites

- .NET 9 SDK
- MySQL Server
- AWS Account with:
  - Cognito User Pool configured
  - S3 Bucket created
  - IAM User with S3 access credentials

### 1. Configure AWS Cognito

1. Create a User Pool in AWS Cognito
2. Add custom attribute: `custom:role` (String type)
3. Create an App Client (without client secret)
4. Enable USER_PASSWORD_AUTH flow
5. Configure email verification
6. Note down:
   - User Pool ID
   - Client ID
   - Region

### 2. Configure AWS S3

1. Create an S3 bucket (e.g., `food-hub-s3-bucket`)
2. Enable public access for images
3. Add CORS configuration:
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
4. Create IAM user with S3 permissions and generate Access Key/Secret Key

### 3. Update appsettings.json

Update `Food-Hub/appsettings.json`:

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
    "BucketName": "food-hub-s3-bucket",
    "AccessKey": "YOUR_AWS_ACCESS_KEY",
    "SecretKey": "YOUR_AWS_SECRET_KEY"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**⚠️ Production**: Use environment variables for credentials, not appsettings.json!

### 4. Database Setup

Run migrations:
```bash
cd d:\food-Hub-Backend\Food-Hub
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

The API will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger**: https://localhost:5001/swagger

---

## Architecture

### Layer Structure

```
┌─────────────────────────────────────────────────────────────┐
│                     API Layer (Controllers)                  │
│  - Authentication, Customer, Merchant, Photos Controllers    │
└──────────────────┬──────────────────────────────────────────┘
                   │
┌──────────────────▼──────────────────────────────────────────┐
│          Application Layer (Services & DTOs)                 │
│  - Abstractions (IServices)                                  │
│  - DTOs (Input/Output Models)                                │
│  - NO AWS SDK, EF Core, or Infrastructure dependencies      │
└──────────────────┬──────────────────────────────────────────┘
                   │
┌──────────────────▼──────────────────────────────────────────┐
│     Infrastructure Layer (Implementations)                   │
│  - Service Implementations                                   │
│  - EF Core DbContext & Repositories                         │
│  - AWS S3 Integration                                        │
│  - Caching Service                                           │
└──────────────────┬──────────────────────────────────────────┘
                   │
┌──────────────────▼──────────────────────────────────────────┐
│              Core/Domain Layer (Entities)                    │
│  - ApplicationUser, Customer, Restaurant, Product, etc.      │
│  - Enums, Domain Interfaces                                  │
└─────────────────────────────────────────────────────────────┘
```

### Key Design Patterns

1. **Repository Pattern**: `IRepository<T>`, `IUnitOfWork`
2. **Dependency Injection**: All services registered in `Program.cs`
3. **Clean Architecture**: Clear separation of concerns
4. **CQRS-like**: Separate DTOs for commands and queries
5. **Caching Strategy**: Cache-aside pattern with invalidation

---

## AWS S3 Image Storage

### Overview

All images are stored in Amazon S3. The database only stores the public S3 URLs.

### S3 Folder Structure

```
food-hub-s3-bucket/
├── users/              # Customer profile photos
│   └── {guid}_{filename}
├── merchants/          # Merchant profile photos + restaurant covers
│   └── {guid}_{filename}
└── food/              # Product/menu item photos
    └── {guid}_{filename}
```

### Image URL Format

All image URLs follow this pattern:
```
https://{bucket-name}.s3.{region}.amazonaws.com/{folder}/{guid}_{filename}
```

Example:
```
https://food-hub-s3-bucket.s3.us-east-1.amazonaws.com/users/abc123-def456_profile.jpg
```

### Upload Flow

1. **Client** sends POST request with multipart/form-data
2. **Controller** extracts `userId` from JWT token
3. **Service** calls `PhotoAccessorService.AddPhoto()`
4. **PhotoAccessorService** uploads to S3 and returns URL
5. **Service** saves URL to database
6. **Controller** returns URL to client

### Database Entities (Images)

#### UserPhoto
```sql
UserId (PK, FK) | Url (nvarchar - S3 URL)
```

#### ProductPhoto
```sql
ProductPhotoId (PK) | ProductId (FK) | ImageUrl (S3 URL) | IsMain (bit)
```

#### Restaurant
```sql
UserId (PK) | RestaurantName | ImageUrl (S3 URL) | ...
```

---

## API Reference

### Base URL
```
https://localhost:5001/api
```

### Authentication Endpoints (Public)

#### Sign Up
```http
POST /api/auth/signup
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "Test@1234",
  "role": "Customer"  // or "Merchant"
}
```

#### Confirm Sign Up
```http
POST /api/auth/confirm-signup
Content-Type: application/json

{
  "email": "john@example.com",
  "confirmationCode": "123456"
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "Test@1234"
}

Response:
{
  "accessToken": "eyJra...",
  "idToken": "eyJra...",
  "role": "Customer"
}
```

**💡 Important**: Use the `idToken` in the Authorization header for subsequent requests!

#### Other Auth Endpoints
- `POST /api/auth/resend-confirmation` - Resend confirmation code
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password with code
- `POST /api/auth/change-password` - Change password (requires token)

---

### Customer Endpoints

**Authorization**: All require `Authorization: Bearer {idToken}` with Customer role

#### Get Customer Profile
```http
GET /api/CustomerProfile/get-customer-profile
Authorization: Bearer {idToken}

Response:
{
  "userId": "abc123",
  "email": "john@example.com",
  "phoneNumber": "+1234567890",
  "firstName": "John",
  "lastName": "Doe",
  "profilePhotoUrl": "https://bucket.s3.region.amazonaws.com/users/guid_photo.jpg",
  "addresses": [...]
}
```

#### Update Customer Profile
```http
PUT /api/CustomerProfile/update-profile
Authorization: Bearer {idToken}
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "gender": "Male",
  "dateOfBirth": "1990-05-15"
}
```

#### Upload Profile Photo
```http
POST /api/CustomerProfile/upload-photo
Authorization: Bearer {idToken}
Content-Type: multipart/form-data

file: [binary image data]

Response:
{
  "photoUrl": "https://bucket.s3.region.amazonaws.com/users/guid_photo.jpg",
  "message": "Photo updated successfully"
}
```

#### Address Management
- `POST /api/CustomerProfile/add-adress` - Add address
- `DELETE /api/CustomerProfile/delete-adress/{id}` - Remove address
- `PUT /api/CustomerProfile/set-adress-default/{id}` - Set default address

---

### Merchant Endpoints

**Authorization**: All require `Authorization: Bearer {idToken}` with Merchant role

#### Get Merchant Profile
```http
GET /api/MerchantProfile/get-merchant-profile
Authorization: Bearer {idToken}

Response:
{
  "userId": "xyz789",
  "email": "merchant@restaurant.com",
  "phoneNumber": "+9876543210",
  "profilePhotoUrl": "https://bucket.s3.region.amazonaws.com/merchants/guid_avatar.jpg",
  "restaurantName": "Best Burgers",
  "restaurantDescription": "The finest burgers in town",
  "restaurantImageUrl": "https://bucket.s3.region.amazonaws.com/merchants/guid_cover.jpg",
  "isOpen": true,
  "addresses": [...]
}
```

#### Update Restaurant Info
```http
PUT /api/MerchantProfile/update-restaurant
Authorization: Bearer {idToken}
Content-Type: application/json

{
  "restaurantName": "Best Burgers Deluxe",
  "restaurantDescription": "The best pizza in town!",
  "isOpen": true
}
```

#### Upload Merchant Profile Photo
```http
POST /api/MerchantProfile/upload-photo
Authorization: Bearer {idToken}
Content-Type: multipart/form-data

file: [binary image data]
```

#### Upload Restaurant Cover Image
```http
POST /api/MerchantProfile/upload-restaurant-cover
Authorization: Bearer {idToken}
Content-Type: multipart/form-data

file: [binary image data]
```

---

### Product Photo Endpoints

#### Upload Multiple Product Photos
```http
POST /api/Photos/add-product-photos
Authorization: Bearer {idToken}
Content-Type: multipart/form-data

Files: [image1, image2, image3]
ProductId: 123

Response:
{
  "isSuccess": true,
  "message": "Photos added successfully",
  "data": [
    {
      "url": "https://bucket.s3.region.amazonaws.com/food/guid1_burger.jpg",
      "urlId": 456
    },
    {
      "url": "https://bucket.s3.region.amazonaws.com/food/guid2_pizza.jpg",
      "urlId": 457
    }
  ]
}
```

#### Set Product Photo as Main
```http
PUT /api/Photos/set-main/{photoId}
Authorization: Bearer {idToken}
```

---

## Authentication & Authorization

### JWT Token Structure

Cognito returns two tokens:
- **Access Token**: For AWS services (not used in this API)
- **ID Token**: Contains user claims, use this for API authorization

### Claims in ID Token

```json
{
  "sub": "abc123-def-456",           // Unique user ID (use this as userId)
  "email": "user@example.com",
  "custom:role": "Customer",          // Custom role claim
  "email_verified": true
}
```

### Extracting Claims in Controllers

```csharp
var userId = User.FindFirst("sub")?.Value;
var role = User.FindFirst("custom:role")?.Value;
```

### Authorization Policies

Defined in `Program.cs`:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireClaim("custom:role", "Customer"));

    options.AddPolicy("MerchantOnly", policy =>
        policy.RequireClaim("custom:role", "Merchant"));
});
```

Usage:
```csharp
[Authorize(Policy = "CustomerOnly")]
public class CustomerProfileController : ControllerBase { }

[Authorize(Policy = "MerchantOnly")]
public class MerchantProfileController : ControllerBase { }
```

---

## Database Schema

### Core Entities

#### ApplicationUser (Identity)
```csharp
public class ApplicationUser : IdentityUser
{
    public string CognitoSub { get; set; }
    public string RoleType { get; set; }
    
    // Navigation Properties
    public virtual Customer Customer { get; set; }
    public virtual Restaurant Restaurant { get; set; }
    public virtual UserPhoto UserPhoto { get; set; }
    public virtual ICollection<Address> Addresses { get; set; }
}
```

#### Customer
```csharp
public class Customer
{
    public string UserId { get; set; }  // PK, FK to ApplicationUser
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    
    public virtual ApplicationUser User { get; set; }
}
```

#### Restaurant
```csharp
public class Restaurant
{
    public string UserId { get; set; }  // PK, FK to ApplicationUser
    public string RestaurantName { get; set; }
    public string RestaurantDescription { get; set; }
    public string ImageUrl { get; set; }  // S3 URL
    public bool IsOpen { get; set; }
    
    public virtual ApplicationUser User { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
```

#### Product
```csharp
public class Product
{
    public int ProductId { get; set; }
    public string RestaurantId { get; set; }
    public string ProductName { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    
    public virtual Restaurant Restaurant { get; set; }
    public virtual ICollection<ProductPhoto> ProductPhotos { get; set; }
}
```

### Auto-Creation on Signup

When a user signs up through Cognito:
1. `AuthService.SignUpAsync()` creates user in Cognito
2. `LocalUserService.CreateUserAsync()` creates `ApplicationUser` in local DB
3. **Auto-creates** either `Customer` or `Restaurant` entity based on role
4. This prevents null reference exceptions when accessing `user.Customer` or `user.Restaurant`

---

## Deployment

### Production Checklist

#### Security
- [ ] Move AWS credentials to environment variables
- [ ] Update CORS origins to specific domains
- [ ] Enable HTTPS only
- [ ] Set proper JWT token expiration times
- [ ] Configure rate limiting
- [ ] Review S3 bucket policies

#### AWS Configuration
- [ ] Create production S3 bucket
- [ ] Set up CloudFront CDN (optional)
- [ ] Configure S3 lifecycle policies
- [ ] Enable S3 versioning for backup
- [ ] Set up CloudWatch logging

#### Database
- [ ] Run migrations on production database
- [ ] Set up automated backups
- [ ] Configure connection pooling
- [ ] Implement database monitoring

#### Application
- [ ] Configure application insights
- [ ] Set up health check endpoints
- [ ] Enable detailed logging
- [ ] Configure caching with Redis (optional)

### Environment Variables

For production, use environment variables instead of appsettings.json:

```bash
AWS__AccessKey=your-production-key
AWS__SecretKey=your-production-secret
AWS__Region=us-east-1
AWS__BucketName=food-hub-production-bucket

Cognito__UserPoolId=us-east-1_XXXXXXXXX
Cognito__ClientId=your-production-client-id

ConnectionStrings__DefaultConnection=Server=prod-server;Database=FoodHubDb;...
```

---

## Troubleshooting

### Common Issues

#### "User ID not found in token"
**Solution**: Make sure you're using the `idToken` (not `accessToken`) in the Authorization header.

#### S3 Upload Fails
**Solutions**:
- Verify AWS credentials in appsettings.json
- Check S3 bucket permissions
- Ensure bucket name is correct
- Verify IAM user has `s3:PutObject` permission

#### "Unauthorized" Error
**Solutions**:
- Check if token is expired (login again)
- Verify Authorization header format: `Bearer {token}`
- Ensure endpoint policy matches user role

#### Images Return 403 Forbidden
**Solution**: Check S3 bucket public-read policy and CORS configuration

#### Database Connection Errors
**Solutions**:
- Verify MySQL is running
- Check connection string in appsettings.json
- Run `dotnet ef database update`

#### Role-Based Authorization Not Working
**Solution**: Ensure the `custom:role` attribute is set in Cognito during signup and appears in the JWT token claims.

#### Null Reference: user.Customer or user.Restaurant
**Solution**: Ensure `LocalUserService.CreateUserAsync` is creating profile entities. This should be auto-fixed in the current implementation.

### Testing Tips

1. **Use Swagger UI**: Navigate to `/swagger` for interactive API documentation
2. **Check Logs**: Monitor console output for detailed error messages
3. **Token Inspection**: Use [jwt.io](https://jwt.io) to decode and inspect JWT tokens
4. **S3 Verification**: Check S3 bucket to verify files are uploaded correctly
5. **Cache Testing**: Use different requests to verify caching is working

---

## Development Guide

### Adding a New Feature

1. **Define Entity** in `Core/Entities`
2. **Create DTOs** in `Application/Models`
3. **Define Interface** in `Application/Abstraction`
4. **Implement Service** in `Infrastructure/Implementation`
5. **Create Controller** in `API/Controllers`
6. **Register DI** in `Program.cs`

### Running Tests

```bash
# Build solution
dotnet build

# Run all tests
dotnet test

# Run specific test project
dotnet test Food-Hub.Tests
```

### Code Style

- Follow Clean Architecture principles
- Use async/await for all I/O operations
- Inject dependencies through constructors
- Never use `DbContext` directly outside Infrastructure layer
- Always validate input in controllers
- Use meaningful variable and method names

---

## Quick Reference

### Customer Workflow
1. Sign up → Confirm → Login
2. Get profile → Update profile → Upload photo
3. Add addresses → Set default
4. Browse restaurants → Place order

### Merchant Workflow
1. Sign up → Confirm → Login
2. Get profile → Update restaurant info
3. Upload profile photo → Upload restaurant cover
4. Add products → Upload product photos
5. Manage orders

### Common Commands

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run application
dotnet run --project Food-Hub

# Create migration
dotnet ef migrations add MigrationName -p Food-Hub.Infrastructure -s Food-Hub

# Update database
dotnet ef database update -p Food-Hub.Infrastructure -s Food-Hub

# Drop database
dotnet ef database drop -p Food-Hub.Infrastructure -s Food-Hub
```

---

## Support & Resources

### Documentation
- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core)
- [AWS Cognito Docs](https://docs.aws.amazon.com/cognito)
- [AWS S3 SDK for .NET](https://docs.aws.amazon.com/sdk-for-net/v3/developer-guide/welcome.html)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

### Contact
For questions or issues, create an issue in the repository.

---

## License

[Specify your license here]

---

**Last Updated**: 2025-12-06  
**Version**: 1.0  
**Status**: ✅ Production Ready
