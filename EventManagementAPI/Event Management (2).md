1. Create an Angular application named event-management-ui for eventmanagement.Api inside Demos folder

1.1 Requirements:

Use Angular installed version
Generate components for Login, Event List, and Booking
Use Standalone Component pattern
Configure routing

2.Implement authentication in Angular.

2.1 Requirements:

Create AuthService
Store JWT token in localStorage
Create an HTTP interceptor to attach the JWT token to all API requests

3. Connect the Angular UI with backend APIs.

3.1 Requirements:

Fetch and display the events list
Allow users to book events
Display user-specific bookings
Add route guards so /events and /bookings are accessible only when a valid token exists
Add a Logout button and handle token expiration in the UI
Create an HTTP service for user registration
Create a Registration screen for account creation
Add an Admin-only Event Creation screen in the Angular UI
Restrict Event Creation to users with the Admin role
Display appropriate error and success messages for all API operations
Use environment files for API base URLs
Follow Angular standalone component architecture and best practices
Ensure all API calls are made through dedicated services using HttpClient
Implement role-based navigation and menu visibility based on JWT claims
Redirect unauthenticated users to the Login page
Persist authentication state after page refresh using the stored JWT token
Add loading indicators during API calls
Validate forms using Angular Reactive Forms
Handle API errors globally using interceptors where appropriate
Secure routes using CanActivate route guards
Implement a shared layout with navigation for authenticated users only