# Vesper - SaaS MVP Application

A complete Blazor Server SaaS MVP application with PostgreSQL backend, featuring user authentication, subscription management, and asset tracking.

## Features

### 🌐 Public Website
- **Landing Page**: Modern, responsive design with hero section, features, pricing teaser, and contact sections
- **Multi-Step Registration**: 3-step signup wizard with plan selection, account creation, and billing information
- **Authentication**: Secure login/logout with session management
- **Password Reset**: Complete password reset flow with token-based verification

### 🔐 Authentication & Authorization
- Session-based authentication with encrypted token storage
- Protected routes with authorization middleware
- Automatic redirects for authenticated/unauthenticated users
- Custom authentication state provider

### 📊 User Dashboard
- Asset grid with search and filter functionality
- Market indices display (S&P 500, Nasdaq, Dow Jones)
- Quick stats showing total assets, plan, and member since date
- Responsive card-based layout

### 📈 Asset Management
- Asset detail pages with charts and metadata
- Placeholder visualizations for market data
- Navigation tabs for different views (Overview, News, Ideas, etc.)
- Chart timeframe controls (1D, 5D, 1M, 6M, YTD, 1Y, 5Y, Max)

### 👤 User Profile
- View and edit profile information
- Subscription details display
- Account management actions
- Change password functionality

### 💳 Subscription Plans
Four pricing tiers:
- **Essential**: $29/month - Perfect for individuals
- **Plus**: $79/month - Best for small teams (Most Popular)
- **Premium**: $149/month - For growing businesses
- **Ultimate**: $299/month - Enterprise solution

## Technology Stack

- **.NET 9.0**: Latest .NET framework
- **Blazor Server**: Server-side Blazor with SignalR
- **Entity Framework Core 9.0**: ORM for database access
- **PostgreSQL**: Relational database
- **Npgsql**: PostgreSQL provider for EF Core
- **ProtectedLocalStorage**: Encrypted browser storage for session tokens

## Database Schema

### Users Table
- Id (Primary Key)
- Email (Unique)
- PasswordHash
- Name
- Organization
- PlanName
- BillingInfo (JSONB)
- EmailConfirmed
- CreatedAt

### Sessions Table
- SessionId (Primary Key)
- UserId (Foreign Key)
- Token (Unique)
- ExpiresAt
- CreatedAt

### PasswordResetTokens Table
- Token (Primary Key)
- UserId (Foreign Key)
- ExpiresAt
- CreatedAt

### Assets Table
- Id (Primary Key)
- UserId (Foreign Key)
- Name
- Description
- ThumbnailUrl
- AssetData (JSONB)
- CreatedAt
- UpdatedAt

## Prerequisites

- .NET 9.0 SDK
- PostgreSQL 12 or higher
- A code editor (Visual Studio, VS Code, or Rider)

## Setup Instructions

### 1. Install PostgreSQL

Download and install PostgreSQL from [postgresql.org](https://www.postgresql.org/download/)

Default credentials:
- Host: localhost
- Port: 5432
- Username: postgres
- Password: postgres
- Database: saasmvp

### 2. Configure Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=saasmvp;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Run the Application

```bash
dotnet run
```

The application will be available at:
- HTTPS: https://localhost:7154
- HTTP: http://localhost:5111

### 5. Database Initialization

The application automatically:
- Creates the database if it doesn't exist
- Creates all required tables
- Seeds sample assets (S&P 500, Nasdaq, Dow Jones) for the first user

## Testing Guide

### Test Registration Flow

1. Navigate to https://localhost:7154
2. Click "Get Started" or "Sign Up"
3. **Step 1**: Select a pricing plan (e.g., "Plus")
4. **Step 2**: Fill in account information:
   - Name: Test User
   - Email: test@example.com
   - Password: Test123!
   - Organization: Test Company
5. **Step 3**: Fill in billing information (optional for trial)
6. Click "Complete Registration"
7. You should be automatically logged in and redirected to the dashboard

### Test Login Flow

1. Navigate to https://localhost:7154/login
2. Enter credentials:
   - Email: test@example.com
   - Password: Test123!
3. Check "Remember me" (optional)
4. Click "Sign In"
5. You should be redirected to the dashboard

### Test Dashboard

1. After logging in, you should see:
   - Market indices (Nasdaq, S&P 500, Dow Jones)
   - Quick stats (Total Assets, Plan, Member Since)
   - Asset grid with 3 sample assets
2. Try the search box to filter assets
3. Click on an asset card to view details

### Test Asset Detail Page

1. Click on any asset from the dashboard
2. You should see:
   - Asset header with icon and description
   - Current price and change percentage
   - Navigation tabs
   - Chart placeholder with timeframe controls
   - Asset metadata

### Test Profile Management

1. Click "Profile" in the navigation bar
2. View your profile information
3. Update your name or organization
4. Click "Save Changes"
5. Verify the success message

### Test Password Reset

1. Log out from the application
2. Navigate to https://localhost:7154/login
3. Click "Forgot password?"
4. Enter your email address
5. Click "Send Reset Link"
6. Check the console output for the reset link
7. Copy the token from the console
8. Navigate to the reset link
9. Enter a new password
10. Click "Reset Password"
11. Log in with the new password

### Test Logout

1. Click "Logout" in the navigation bar
2. You should be redirected to the login page
3. Try accessing https://localhost:7154/dashboard
4. You should be redirected to the login page

## Project Structure

```
SaasMVP/
├── Data/
│   └── ApplicationDbContext.cs       # EF Core DbContext
├── Models/
│   ├── User.cs                       # User entity
│   ├── Session.cs                    # Session entity
│   ├── PasswordResetToken.cs         # Password reset token entity
│   ├── Asset.cs                      # Asset entity
│   └── DTOs/
│       └── RegistrationDto.cs        # Data transfer objects
├── Services/
│   ├── AuthenticationService.cs      # Authentication logic
│   ├── SessionService.cs             # Session management
│   ├── AssetService.cs               # Asset CRUD operations
│   └── CustomAuthenticationStateProvider.cs  # Auth state provider
├── Pages/
│   ├── Index.razor                   # Landing page
│   ├── Signup.razor                  # Multi-step registration
│   ├── Login.razor                   # Login page
│   ├── ResetPassword.razor           # Password reset
│   ├── Dashboard.razor               # User dashboard
│   ├── AssetDetail.razor             # Asset detail page
│   └── Profile.razor                 # User profile
├── Shared/
│   ├── NavBar.razor                  # Navigation component
│   ├── Alert.razor                   # Alert component
│   ├── LoadingSpinner.razor          # Loading spinner
│   ├── AssetCard.razor               # Asset card component
│   ├── PricingCard.razor             # Pricing card component
│   ├── MainLayout.razor              # Main layout
│   └── RedirectToLogin.razor         # Redirect component
├── wwwroot/
│   ├── css/
│   │   └── app.css                   # Custom styles
│   └── images/                       # Image assets
├── Program.cs                        # Application entry point
├── appsettings.json                  # Configuration
└── SaasMVP.csproj                    # Project file
```

## Security Notes

⚠️ **Important**: This is an MVP application. For production use, consider:

1. **Password Hashing**: Replace SHA256 with BCrypt or Argon2
2. **Email Service**: Integrate a real email service (SendGrid, AWS SES, etc.)
3. **HTTPS**: Enforce HTTPS in production
4. **CORS**: Configure CORS policies appropriately
5. **Rate Limiting**: Add rate limiting for authentication endpoints
6. **Input Validation**: Add comprehensive server-side validation
7. **SQL Injection**: EF Core provides protection, but review all queries
8. **XSS Protection**: Blazor provides automatic encoding, but review custom HTML
9. **Session Security**: Consider shorter session expiration times
10. **Environment Variables**: Store sensitive configuration in environment variables

## Known Limitations

- Password reset emails are logged to console (no email integration)
- No email verification flow
- No payment processing integration
- Charts are placeholders (no real data visualization)
- No admin panel
- No multi-tenancy support
- No API endpoints

## Future Enhancements

- [ ] Email verification flow
- [ ] Payment integration (Stripe, PayPal)
- [ ] Real-time chart data with TradingView or Chart.js
- [ ] Admin dashboard
- [ ] API endpoints for mobile apps
- [ ] Two-factor authentication
- [ ] Social login (Google, Microsoft)
- [ ] Export functionality (PDF, CSV)
- [ ] Notifications system
- [ ] Activity logs
- [ ] Team collaboration features

## License

This is an MVP application for demonstration purposes.

## Support

For issues or questions, please create an issue in the repository.

