# Testing Checklist for Vesper SaaS MVP

## Prerequisites
- [ ] PostgreSQL is installed and running
- [ ] Database connection string is configured in appsettings.json
- [ ] Application is running (`dotnet run`)
- [ ] Browser is open at https://localhost:7154

## 1. Landing Page Tests

### Visual Tests
- [ ] Hero section displays correctly with title and subtitle
- [ ] "Get Started" and "Log In" buttons are visible in navigation
- [ ] Features section shows 4 feature cards with icons
- [ ] Insights section displays with 3 insight items
- [ ] Pricing teaser section is visible
- [ ] Contact section displays at the bottom
- [ ] All sections are responsive on mobile (resize browser)

### Functionality Tests
- [ ] Clicking "Get Started" navigates to /signup
- [ ] Clicking "Log In" navigates to /login
- [ ] Navigation links work (Features, Pricing, Contact)
- [ ] Brand logo links back to home page

## 2. Registration Flow Tests

### Step 1: Plan Selection
- [ ] Navigate to /signup
- [ ] All 4 pricing plans are displayed
- [ ] "Plus" plan shows "Most Popular" badge
- [ ] Clicking a plan card selects it (visual feedback)
- [ ] "Continue" button is enabled after selecting a plan
- [ ] Clicking "Continue" advances to Step 2

### Step 2: Account Information
- [ ] Form displays with Name, Email, Password, Organization fields
- [ ] All fields are required (test by clicking "Continue" without filling)
- [ ] Email validation works (test with invalid email)
- [ ] Password field is masked
- [ ] "Back" button returns to Step 1
- [ ] "Continue" button advances to Step 3 with valid data

### Step 3: Billing Information
- [ ] Form displays with billing fields
- [ ] Trial information is shown
- [ ] "Skip for now" button is visible
- [ ] "Back" button returns to Step 2
- [ ] "Complete Registration" creates account and logs in
- [ ] User is redirected to /dashboard after successful registration

### Error Handling
- [ ] Duplicate email shows error message
- [ ] Invalid email format shows validation error
- [ ] Empty required fields show validation errors
- [ ] Network errors display appropriate messages

## 3. Login Flow Tests

### Successful Login
- [ ] Navigate to /login
- [ ] Split layout displays (branding on left, form on right)
- [ ] Enter valid credentials
- [ ] "Remember me" checkbox is functional
- [ ] Clicking "Sign In" logs in and redirects to /dashboard
- [ ] Session persists after page refresh (if "Remember me" checked)

### Failed Login
- [ ] Invalid email shows error message
- [ ] Invalid password shows error message
- [ ] Error message is displayed in alert component
- [ ] Form fields are not cleared after error

### Navigation
- [ ] "Forgot password?" link navigates to /reset-password
- [ ] "Sign up" link navigates to /signup
- [ ] Vesper logo links to home page

## 4. Dashboard Tests

### Authorization
- [ ] Accessing /dashboard without login redirects to /login
- [ ] After login, dashboard is accessible
- [ ] Logging out and trying to access dashboard redirects to /login

### Visual Elements
- [ ] Dashboard header shows "Welcome back, [Name]"
- [ ] Search box is visible
- [ ] Market indices section displays 3 cards (Nasdaq, S&P 500, Dow)
- [ ] Quick stats show Total Assets, Plan, Member Since
- [ ] Asset grid displays sample assets (3 cards)
- [ ] Each asset card shows thumbnail, name, description, date

### Functionality
- [ ] Search box filters assets by name
- [ ] Clicking an asset card navigates to /asset/{id}
- [ ] Empty search shows "No assets found" message
- [ ] Navigation bar shows "Dashboard" and "Profile" links
- [ ] "Logout" button is visible

## 5. Asset Detail Page Tests

### Authorization
- [ ] Accessing /asset/{id} without login redirects to /login
- [ ] User can only view their own assets
- [ ] Invalid asset ID shows error or redirects

### Visual Elements
- [ ] Asset header displays with icon, name, description
- [ ] Price section shows current price and change
- [ ] Navigation tabs are visible (Overview, News, Ideas, etc.)
- [ ] Chart section displays with placeholder
- [ ] Timeframe controls are visible (1D, 5D, 1M, etc.)
- [ ] Asset metadata card shows details

### Functionality
- [ ] Back button returns to dashboard
- [ ] Tab buttons are clickable (visual feedback)
- [ ] Timeframe buttons are clickable (visual feedback)
- [ ] Chart placeholder displays correctly

## 6. Profile Page Tests

### Authorization
- [ ] Accessing /profile without login redirects to /login
- [ ] After login, profile page is accessible

### Visual Elements
- [ ] Profile header displays "Account Settings"
- [ ] Profile information section shows Name, Email, Organization
- [ ] Subscription information displays Plan, Member Since, Email Status
- [ ] Account actions section shows "Change Password" and "Logout"
- [ ] Danger zone section is visible (Delete Account disabled)

### Functionality
- [ ] Name field can be edited
- [ ] Organization field can be edited
- [ ] Email field is disabled (cannot be changed)
- [ ] "Save Changes" button updates profile
- [ ] Success message displays after saving
- [ ] "Change Password" button is clickable
- [ ] "Logout" button logs out and redirects to /login
- [ ] "Delete Account" button is disabled

## 7. Password Reset Flow Tests

### Request Reset
- [ ] Navigate to /reset-password (or click "Forgot password?" on login)
- [ ] Form displays with email field
- [ ] Enter registered email address
- [ ] Click "Send Reset Link"
- [ ] Success message displays "Check your email"
- [ ] Console shows reset link (check terminal output)

### Reset Password
- [ ] Copy token from console output
- [ ] Navigate to /reset-password?token={TOKEN}
- [ ] Form displays with "New Password" and "Confirm Password" fields
- [ ] Enter new password in both fields
- [ ] Click "Reset Password"
- [ ] Success message displays
- [ ] User is redirected to /login
- [ ] Can log in with new password

### Error Handling
- [ ] Invalid token shows error message
- [ ] Expired token shows error message
- [ ] Mismatched passwords show validation error
- [ ] Empty fields show validation errors

## 8. Logout Tests

### Logout Functionality
- [ ] Click "Logout" in navigation bar
- [ ] User is redirected to /login
- [ ] Session is cleared (check browser storage)
- [ ] Accessing protected routes redirects to /login
- [ ] "Log In" and "Get Started" buttons appear in navigation

## 9. Navigation Tests

### Public Navigation (Not Logged In)
- [ ] Navigation shows: Features, Pricing, Contact, Log In, Get Started
- [ ] All links work correctly
- [ ] Brand logo links to home page

### Authenticated Navigation (Logged In)
- [ ] Navigation shows: Dashboard, Profile, Logout
- [ ] All links work correctly
- [ ] Brand logo links to home page
- [ ] User name is displayed (if implemented)

## 10. Responsive Design Tests

### Desktop (1920x1080)
- [ ] All sections display correctly
- [ ] Navigation is horizontal
- [ ] Asset grid shows 3-4 columns
- [ ] Pricing cards show in a row

### Tablet (768x1024)
- [ ] All sections display correctly
- [ ] Navigation may collapse
- [ ] Asset grid shows 2 columns
- [ ] Pricing cards show 2 per row

### Mobile (375x667)
- [ ] All sections display correctly
- [ ] Navigation collapses to hamburger menu (if implemented)
- [ ] Asset grid shows 1 column
- [ ] Pricing cards stack vertically
- [ ] Forms are easy to fill on mobile
- [ ] Buttons are large enough to tap

## 11. Database Tests

### Data Persistence
- [ ] User registration creates record in Users table
- [ ] Login creates session in Sessions table
- [ ] Password reset creates token in PasswordResetTokens table
- [ ] Sample assets are created for first user
- [ ] Profile updates persist after page refresh
- [ ] Session persists after browser restart (if "Remember me" checked)

### Data Integrity
- [ ] Email uniqueness is enforced
- [ ] Foreign key relationships work correctly
- [ ] Cascade delete works (deleting user deletes sessions)
- [ ] Timestamps are set correctly (CreatedAt, UpdatedAt)

## 12. Security Tests

### Authentication
- [ ] Unauthenticated users cannot access protected routes
- [ ] Session tokens are encrypted in browser storage
- [ ] Passwords are hashed in database (not plain text)
- [ ] Session expiration works correctly

### Authorization
- [ ] Users can only view their own assets
- [ ] Users can only edit their own profile
- [ ] Direct URL access to protected routes is blocked

### Input Validation
- [ ] SQL injection attempts are blocked (EF Core protection)
- [ ] XSS attempts are encoded (Blazor protection)
- [ ] Email format is validated
- [ ] Required fields are enforced

## 13. Error Handling Tests

### Network Errors
- [ ] Database connection failure shows appropriate error
- [ ] Timeout errors are handled gracefully
- [ ] Server errors show user-friendly messages

### Validation Errors
- [ ] Form validation errors are displayed clearly
- [ ] Error messages are helpful and specific
- [ ] Errors are cleared when corrected

### 404 Errors
- [ ] Invalid routes show "Not found" page
- [ ] Invalid asset IDs show error or redirect

## 14. Performance Tests

### Page Load Times
- [ ] Landing page loads in < 2 seconds
- [ ] Dashboard loads in < 3 seconds
- [ ] Asset detail page loads in < 2 seconds
- [ ] Navigation between pages is smooth

### Database Queries
- [ ] Asset search is fast (< 1 second)
- [ ] Profile updates are fast (< 1 second)
- [ ] Login is fast (< 2 seconds)

## Test Results Summary

**Date**: _______________
**Tester**: _______________
**Environment**: _______________

**Total Tests**: _______________
**Passed**: _______________
**Failed**: _______________
**Blocked**: _______________

### Critical Issues Found:
1. 
2. 
3. 

### Minor Issues Found:
1. 
2. 
3. 

### Recommendations:
1. 
2. 
3. 

### Sign-off:
- [ ] All critical tests passed
- [ ] All security tests passed
- [ ] Application is ready for deployment

