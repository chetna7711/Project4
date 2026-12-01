You are helping me build a .NET Web API, one small step at a time. I am a trainee, so keep the code simple and readable, and after each step explain in simple words what you did and why.

PROJECT
Name: MemberApi (Member Details and Login Flow).
Goal: a member can register, log in, recover a forgotten password using a security question, view and update their profile, change their password, and log out.
The design documents are in the docs folder (FSD and Database Design). If anything in my prompt is unclear, read them before you guess.

TECH
- ASP.NET Core Web API using controllers (not minimal APIs). Use the latest LTS .NET SDK installed on my machine; run "dotnet --version" and tell me which one you use.
- Entity Framework Core with SQL Server.
- JWT bearer tokens signed with HS256.
- BCrypt.Net-Next for hashing.
- FluentValidation for request validation.
- xUnit and Moq for unit tests.

LAYERS (keep them separate)
- Controllers: receive the request, call a service, return the HTTP response. No business logic here.
- Services: business rules, hashing, token creation.
- Repositories: all database access with EF Core. Nothing else touches the DbContext.
- Use dependency injection with an interface for every service and repository.

FOLDERS inside MemberApi:
Controllers, Services, Repositories, Entities, Dtos, Validators, Data, Middleware, Exceptions, Common, Settings.

THE 9 ENDPOINTS (all JSON)
1. POST /api/members/register  (public)  -> 201, 400, 409
2. POST /api/auth/login  (public)  -> 200, 400, 401
3. POST /api/auth/forgot-password  (public)  -> 200, 400, 404
4. POST /api/auth/verify-security-answer  (public)  -> 200, 400
5. POST /api/auth/reset-password  (public)  -> 200, 400
6. GET  /api/members/me  (token required)  -> 200, 401, 404
7. PUT  /api/members/me  (token required)  -> 200, 400, 401
8. POST /api/members/me/change-password  (token required)  -> 200, 400, 401
9. POST /api/auth/logout  (token required)  -> 200, 401

RULES YOU MUST FOLLOW IN EVERY STEP
1. JSON uses camelCase. Dates use the format yyyy-MM-dd.
2. Passwords and security answers are stored ONLY as salted hashes. Never return them in a response and never write them to logs.
3. The logged-in member is found from the token (the "sub" claim). Never accept a member id from the client.
4. Every error response has this exact shape:
   { "status": 400, "message": "Validation failed", "errors": [ { "field": "email", "message": "Email is required" } ] }
   For errors without field details, "errors" is an empty list.
5. Unexpected errors return 500 with a generic message. Never return stack traces or SQL errors.
6. Writes to more than one table happen in one transaction (one SaveChanges call is fine). Read-only queries use AsNoTracking.
7. Secrets (the JWT key and the connection string) never go into source code. Use user-secrets or environment variables.
8. Password rule used everywhere: at least 8 characters with an upper case letter, a lower case letter, a digit and a special character.
9. The security question is fixed text: "What is your favourite vacation destination?". Only the answer is stored. Before hashing or comparing, trim the answer and make it lower case.

DO NOT BUILD (not in version 1)
Refresh tokens, token blacklist or revoke table, email sending, OTP, account lockout, roles, admin features, a frontend.

HOW TO WORK
- Do ONLY the step I give you. Do not build things from later steps.
- When the step is done, tell me: which files you created or changed, the commands to run, and how I can test it.
- If you must choose between two ways, choose the simpler one and tell me.
- Do not install packages that I did not ask for without telling me.

Reply "Ready" and wait for Step 1.