## FSD: Member Details and Login Flow (v1.1)

Nov 23, 2026

Version 1.1 adds flow diagrams and request/response structures to every function, address and date of birth to the data model, and a favourite-vacation-destination security question to registration and password recovery.

## Document information

| Item | Details |
| --- | --- |
| Project name | Member Details and Login Flow |
| Document type Version | Functional Specification Document 1.1 |
| Status | Updated draft |
| Based on | Application type ASP.NET Core Web API Business Requirements Document v1.0 (BR-001 to |
| Prepared by | BR-007) Project Development Team |

## Changes in v1.1

| Area Change |
| --- |
| Functional requirements Each FR now has a flow diagram and request and response structures for every API call Data model Member gets address fields; date of birth is kept as a required field; security question and hashed security answer added FR-001 Registration Collects address and the answer to the security question "What is your favourite vacation destination?" |


| Area | Change |
| --- | --- |
| FR-003 Password recovery Now three steps: validate email, answer the |   |
|   | security question, then set a new password. A |
|   | wrong answer shows an error and blocks the reset |
| API summary | 9 endpoints instead of 8 (new verify-security- |
|   | answer endpoint) |
| Tokens | No PasswordResetToken or RevokedToken table. |
|   | Password reset checks the security answer again |
|   | instead of using a reset token, and logout is |
|   | handled by the client discarding its token |

## 1. Introduction

## 1.1 Purpose

This FSD specifies how the Member Details and Login Flow module behaves: the API endpoints, inputs, validations, processing steps, responses and data structures needed to meet the seven business requirements in the BRD. It is the basis for development, unit testing and API documentation.

## 1.2 Scope

Covered: registration, login, password recovery (email check plus security question), view profile, update profile, change password and logout. Not covered, as in the BRD: email delivery, OTP, social login, multi-factor authentication, admin features, role-based access, frontend UI and email-based account activation.

## 1.3 Mapping to the BRD

Each functional requirement FR-00n implements business requirement BR-00n. Business rules RULE-001 to RULE-013 are referenced where they are enforced.


## 2. System overview

## 2.1 Architecture

The module uses a layered ASP.NET Core Web API with Entity Framework Core and a relational database.

| Layer | Responsibility |
| --- | --- |
| Controllers | Receive requests, bind input, return HTTP |
|   | responses. No business logic. |
| Services | Business logic, rule enforcement, access token |
|   | creation and validation. |
| Repositories / EF Core Data access to Member, Education and |   |
|   | Employment. |
| Database | Relational storage with keys and unique |
|   | constraints. |

## 2.2 Actors

Guest can call register, login and the three password recovery endpoints. Registered Member can call the profile, change-password and logout endpoints with a valid token.

## 2.3 General conventions

- Requests and responses use JSON; dates use ISO 8601 (yyyy-MM-dd).

- Protected endpoints require the header Authorization: Bearer <token> .

- Passwords and security answers are stored only as salted hashes (RULE-003); they are never returned or logged.

- The member is identified from the token, never from a client-supplied id (RULE-006).

- Authentication uses JSON Web Tokens (JWT) signed with HMAC SHA-256 (HS256). Claims: sub (member id), email, jti (unique token id), iat, exp, iss and aud. There are no refresh tokens in v1.

- Proposed default, to be confirmed: access token valid for 60 minutes.

- Every error response uses the standard shape in section 6.


## 3. Functional requirements

## 3.1 FR-001 User registration (BR-001)

Endpoint: POST /api/members/register (public). Rules: RULE-001, 002, 003, 013.

## Flow

## Registration saves a member only when the input is valid and the email is new

registration flow · 2 decisions, 2 error exits

Input is validated first, then the email is checked for a duplicate. Only then are the password and the security answer hashed and everything saved in one transaction.


## Request body

| Field | Type Rule |
| --- | --- |
| firstName, lastName | string Required, 2-50 characters |
| email | string Required, valid format, unique |
| password, confirmPassword string Required, minimum 8 characters with upper case, |   |
|   | lower case, digit and special character; must match |
| dateOfBirth | date Required, valid date in the past |
| phone | string Required, 10-15 digits |
| address.addressLine1 | string Required, 5-100 characters |
| address.addressLine2 | string Optional, up to 100 characters |
| address.city, address.state | string Required, 2-50 characters |
| address.postalCode | string Required, 4-10 letters or digits |
| address.country | string Required, 2-50 characters |
| securityAnswer | string Required, 2-100 characters. Answer to the fixed |
|   | question "What is your favourite vacation |
|   | destination?" Used only for password recovery |
|   | (FR-003) |
| education[] | list Degree, institution, yearOfPassing, grade |
|   | (percentage or grade) |
| employment[] | list Company, designation, startDate, endDate |
|   | (optional) |

{

```
"firstName": "John",
"lastName": "Doe",
"email": "john.doe@example.com",
"password": "Strong@123",
"confirmPassword": "Strong@123",
"dateOfBirth": "1999-04-15",
"phone": "9876543210",
"address": {
"addressLine1": "12 MG Road",
```


```
"addressLine2": "Near City Mall",
"city": "Raipur",
"state": "Chhattisgarh",
"postalCode": "492001",
"country": "India"
},
"securityAnswer": "Goa",
"education": [
{ "degree": "B.Tech", "institution": "ABC University", "yearOfPassing":
2021, "grade": "8.2 CGPA" }
],
"employment": [
{ "company": "XYZ Tech", "designation": "Trainee", "startDate": "2024-07-
01", "endDate": null }
]
}
```

## Processing

- 1. Validate every field (server side).

- 2. Reject if the email already exists.

- 3. Hash the password. Trim and lower-case the security answer, then hash it with its own salt.

- 4. Save Member (with address), Education and Employment records in one transaction.

## Responses

## 201 Created

```
{
"memberId": 101,
"email": "john.doe@example.com",
"message": "Registration successful"
}
```

## 400 Bad Request


```
{
"status": 400,
"message": "Validation failed",
"errors": [
{ "field": "securityAnswer", "message": "Security answer is required" }
]
}
```

## 409 Conflict

```
{
"status": 409,
"message": "Email is already registered",
"errors": []
}
```

## 3.2 FR-002 User login (BR-002)

Endpoint: POST /api/auth/login (public). Rules: RULE-004, 005.


## Flow

## Login returns a token only for correct credentials

login flow · 2 decisions, 2 error exits

A wrong email and a wrong password take the same exit, so the response never reveals which one was wrong.

## Request body

| Field | Type Rule |
| --- | --- |
| email | string Required |
| password string Required |   |


```
{
"email": "john.doe@example.com",
"password": "Strong@123"
}
```

## Processing

- 1. Check that both fields are present.

- 2. Find the member by email and verify the password against the stored hash.

- 3. Create a JWT access token signed with HS256, with the claims sub, email, jti, iat, exp, iss and aud.

## Responses

## 200 OK

```
{
"accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
"tokenType": "Bearer",
"expiresAt": "2026-11-23T14:30:00Z",
"memberName": "John Doe"
}
```

## 400 Bad Request

```
{
"status": 400,
"message": "Validation failed",
"errors": [
{ "field": "password", "message": "Password is required" }
]
}
```

## 401 Unauthorized (same message for a wrong email or a wrong password)

```
{
"status": 401,
"message": "Invalid email or password",
"errors": []
}
```


## 3.3 FR-003 Password recovery (BR-003)

Three steps. The email is validated first, then the member must answer the security question given at registration (favourite vacation destination). Only a correct answer allows the password to be changed; a wrong answer shows an error and the password is not changed. No reset token is created or stored: the answer is checked again when the new password is submitted. No email is sent. Rules: RULE-007, 011.

| Step | Endpoint | Input | Behavior |
| --- | --- | --- | --- |
| 1. Validate | POST | email | If the email is |
| email | /api/auth/forgot- |   | registered, return |
|   | password |   | the security |
|   |   |   | question. Otherwise |
|   |   |   | return 404. |
| 2. Verify | POST | email, securityAnswer | If the answer is |
| answer | /api/auth/verify- |   | correct, return 200 |
|   | security-answer |   | so the member can |
|   |   |   | enter a new |
|   |   |   | password. Nothing |
|   |   |   | is stored. Otherwise |
|   |   |   | return 400. |
| 3. Reset | POST /api/auth/reset- | email, securityAnswer, | Check the security |
| password | password | newPassword, | answer again, check |
|   |   | confirmPassword | the new password, |
|   |   |   | update the |
|   |   |   | password hash. |


## Flow


## A password is reset only after the email and the security answer are correct


password recovery flow · 3 steps, 4 decisions

Step 3 checks the security answer again, so a password cannot be reset without the correct answer, even if step 2 is skipped.

## Step 1: Validate email

```
{
"email": "john.doe@example.com"
}
```

## 200 OK (email is registered)

```
{
"email": "john.doe@example.com",
"securityQuestion": "What is your favourite vacation destination?"
}
```

## 404 Not Found (email is not registered)

```
{
"status": 404,
"message": "No account found for this email",
"errors": []
}
```

400 Bad Request: email is missing or not in a valid format.

## Step 2: Verify security answer

| Field | Type Rule |
| --- | --- |
| email | string Required, must be the email from step 1 |
| securityAnswer string Required. Trimmed and lower-cased, then |   |
|   | compared with the stored hash |


```
{
"email": "john.doe@example.com",
"securityAnswer": "Goa"
}
```

## 200 OK (answer is correct)

```
{
"verified": true,
"message": "Answer verified. You can now reset your password"
}
```

## 400 Bad Request (answer is wrong)

```
{
"status": 400,
"message": "Security answer is incorrect",
"errors": []
}
```

No token is created or stored in step 2. It lets the client show the wrong-answer error before asking for a new password; step 3 does not rely on it and checks the answer again.

## Step 3: Reset password

| Field | Type Rule |
| --- | --- |
| email | string Required; the email from step 1 |
| securityAnswer | string Required; trimmed and lower-cased, then |
|   | compared with the stored hash again |
| newPassword | string Required; meets the password rule |
| confirmPassword string Required; must equal newPassword |   |

```
{
"email": "john.doe@example.com",
"securityAnswer": "Goa",
"newPassword": "NewStrong@456",
"confirmPassword": "NewStrong@456"
}
```


## 200 OK

```
{
"message": "Password reset successful"
}
```

400 Bad Request (unknown email, wrong security answer, password mismatch or weak password)

```
{
"status": 400,
"message": "Security answer is incorrect",
"errors": []
}
```

3.4 FR-004 View profile (BR-004)

Endpoint: GET /api/members/me (token required). Rules: RULE-005, 006.


## Flow

## The profile returned is always the token owner's own

view profile flow · 2 decisions, 2 error exits

The member id comes from the token, so there is no way to ask for another member's profile.

## Request

Header Authorization: Bearer <token> . No body and no member id in the URL.

## Processing

- 1. The token middleware validates the token (signature, issuer, audience and expiry).

- 2. Read the member id from the token.

- 3. Load the member with education and employment records.


## Responses

200 OK (the password hash, the security answer hash and token data are never included)

```
{
"memberId": 101,
"firstName": "John",
"lastName": "Doe",
"email": "john.doe@example.com",
"dateOfBirth": "1999-04-15",
"phone": "9876543210",
"address": {
"addressLine1": "12 MG Road",
"addressLine2": "Near City Mall",
"city": "Raipur",
"state": "Chhattisgarh",
"postalCode": "492001",
"country": "India"
},
"education": [
{ "educationId": 1, "degree": "B.Tech", "institution": "ABC University",
"yearOfPassing": 2021, "grade": "8.2 CGPA" }
],
"employment": [
{ "employmentId": 1, "company": "XYZ Tech", "designation": "Trainee",
"startDate": "2024-07-01", "endDate": null }
],
"createdAt": "2026-11-23T08:00:00Z",
"updatedAt": "2026-11-23T08:00:00Z"
}
```

401 Unauthorized (missing, invalid or expired token)

```
{
"status": 401,
"message": "Invalid or expired token",
"errors": []
}
```

404 Not Found (the member no longer exists)


```
{
"status": 404,
"message": "Member not found",
"errors": []
}
```

## 3.5 FR-005 Update profile (BR-005)

Endpoint: PUT /api/members/me (token required). Rules: RULE-002, 005, 006, 013.

## Flow

## A profile update is saved in one transaction or not at all

update profile flow · 2 decisions, 2 error exits

The token is checked before the body is validated. No member id is accepted from the client.


## Request body

Same validation as registration for each field. Email, password and the security answer cannot be changed here.

| Field | Type | Rule |
| --- | --- | --- |
| firstName, lastName | string Required, 2-50 characters |   |
| dateOfBirth | date | Required, valid date in the past |
| phone | string Required, 10-15 digits |   |
| address | object Same fields and rules as registration |   |
| education[], employment[] | list | Replace the full lists (no partial update in v1) |

```
{
"firstName": "John",
"lastName": "Doe",
"dateOfBirth": "1999-04-15",
"phone": "9876543210",
"address": {
"addressLine1": "45 Civil Lines",
"addressLine2": null,
"city": "Raipur",
"state": "Chhattisgarh",
"postalCode": "492001",
"country": "India"
},
"education": [
{ "degree": "B.Tech", "institution": "ABC University", "yearOfPassing":
2021, "grade": "8.2 CGPA" }
],
"employment": [
{ "company": "XYZ Tech", "designation": "Software Trainee", "startDate":
"2024-07-01", "endDate": null }
]
}
```

## Processing

- 1. Validate the token, then validate the body.


- 2. Update the member and replace the education and employment lists in one transaction.

- 3. Set UpdatedAt.

## Responses

200 OK: the updated profile, in the same structure as the response in FR-004.

## 400 Bad Request

```
{
"status": 400,
"message": "Validation failed",
"errors": [
{ "field": "address.postalCode", "message": "Postal code is required" }
]
}
```

## 401 Unauthorized

```
{
"status": 401,
"message": "Invalid or expired token",
"errors": []
}
```

## 3.6 FR-006 Change password (BR-006)

Endpoint: POST /api/members/me/change-password (token required). Rules: RULE-003,

010, 011.


## Flow

## A new password is stored only after three checks pass

change password flow · 3 decisions, 3 error exits

## Request body

| Field | Rule |
| --- | --- |
| currentPassword Required; must match the stored hash |   |
| newPassword | Required; meets the password rule; must differ |
|   | from the current password |
| confirmPassword Required; must equal newPassword |   |


```
{
"currentPassword": "Strong@123",
"newPassword": "NewStrong@456",
"confirmPassword": "NewStrong@456"
}
```

## Processing

- 1. Validate the token.

- 2. Verify the current password against the stored hash.

- 3. Validate the new password.

- 4. Store the new hash.

## Responses

## 200 OK

```
{
"message": "Password changed successfully"
}
```

400 Bad Request (mismatch, weak password or same as the current password)

```
{
"status": 400,
"message": "Validation failed",
"errors": [
{ "field": "newPassword", "message": "New password must differ from the
current password" }
]
}
```

401 Unauthorized (wrong current password or invalid token)

```
{
"status": 401,
"message": "Current password is incorrect",
"errors": []
}
```


## 3.7 FR-007 Logout (BR-007)

Endpoint: POST /api/auth/logout (token required). Rules: RULE-012 (revised, see

section 10).

## Flow

## Logout stores nothing: the client deletes the token

logout flow · 1 decision, 1 error exit

The server keeps no list of tokens, so a token stays valid until it expires. The client must delete it on logout.

## Request

Header Authorization: Bearer <token> . No body.

## Processing

- 1. Validate the token.

- 2. Return success. The server stores nothing; the client deletes its copy of the token.

## Responses

## 200 OK


```
{
"message": "Logged out successfully"
}
```

## 401 Unauthorized (the token is invalid or expired)

```
{
"status": 401,
"message": "Invalid or expired token",
"errors": []
}
```

## 4. Data model

Final column types and the ER diagram are produced in the Database Design phase; these tables fix the fields the functions above need. New in v1.1: the address fields, the explicit required date of birth and the security answer.

## 4.1 Member

| Field | Type | Constraints |
| --- | --- | --- |
|   | (proposed) |   |
| MemberId | int | PK |
| FirstName, LastName | string(50) | Not null |
| Email | string(100) | Unique, not null, indexed |
| PasswordHash | string | Not null; never exposed |
| DateOfBirth | date | Not null; must be in the past |
| Phone | string(15) | Not null; 10-15 digits |
| AddressLine1 | string(100) | Not null |
| AddressLine2 | string(100) | Optional |
| City, State, Country | string(50) | Not null |
| PostalCode | string(10) | Not null |


| Field | Type | Constraints |
| --- | --- | --- |
|   | (proposed) |   |
| SecurityAnswerHash | string | Not null; salted hash of the trimmed, lower- |
|   |   | cased answer to "What is your favourite |
|   |   | vacation destination?"; never exposed |
| CreatedAt, | datetime | Not null |
| UpdatedAt |   |   |

The security question is fixed text defined in the application, so only the answer is stored.

## 4.2 Related entities

| Entity | Key fields | Constraints |
| --- | --- | --- |
| Education | EducationId (PK), MemberId (FK), | Many per member; deleted with |
|   | Degree, Institution, YearOfPassing, | the member |
|   | Grade |   |
| Employment EmploymentId (PK), MemberId (FK), |   | Many per member; EndDate |
|   | Company, Designation, StartDate, | optional |
|   | EndDate |   |

## 5. API summary

| FR | Method and path | Auth Success Failure |   |   |
| --- | --- | --- | --- | --- |
|   |   |   |   | codes |
| FR-001 | POST /api/members/register | No | 201 | 400, 409 |
| FR-002 | POST /api/auth/login | No | 200 | 400, 401 |
| FR-003 (step | POST /api/auth/forgot-password | No | 200 | 400, 404 |
| 1) |   |   |   |   |
| FR-003 (step | POST /api/auth/verify-security-answer No |   | 200 | 400 |
| 2) |   |   |   |   |
| FR-003 (step | POST /api/auth/reset-password | No | 200 | 400 |
| 3) |   |   |   |   |


| FR | Method and path | Auth Success Failure |   |   |
| --- | --- | --- | --- | --- |
|   |   |   |   | codes |
| FR-004 | GET /api/members/me | Yes | 200 | 401, 404 |
| FR-005 | PUT /api/members/me | Yes | 200 | 400, 401 |
| FR-006 | POST /api/members/me/change- | Yes | 200 | 400, 401 |
|   | password |   |   |   |
| FR-007 | POST /api/auth/logout | Yes | 200 | 401 |

## 6. Error handling

All errors use one JSON shape:

```
{
"status": 400,
"message": "Validation failed",
"errors": [
{ "field": "email", "message": "Email is required" }
]
}
```

Unexpected exceptions return 500 with a generic message; stack traces, SQL errors, password data and security answers are never returned or logged. Login errors never reveal whether the email or the password was wrong. Password recovery does tell the caller when an email is not registered (step 1, 404) and when the security answer is wrong (step 2, 400), as required for this flow; see the open items in section 10.

## 7. Security and non-functional specifications

| Area | Specification |
| --- | --- |
| Password storage | Salted hash with a standard algorithm (for example |
|   | BCrypt or PBKDF2); no plain-text storage or |
|   | logging. |


| Area | Specification |
| --- | --- |
| Security answer | Trimmed and lower-cased, then stored as a salted |
|   | hash like a password; never returned, logged or |
|   | shown in any response. Compared in steps 2 and 3 |
|   | of password recovery. |
| Token | JWT (HS256) with sub, email, jti, iat, exp, iss and |
|   | aud claims. On every protected request the |
|   | middleware validates the signature, issuer, |
|   | audience and expiry (no clock skew). Logout is |
|   | handled by the client discarding the token; the |
|   | server keeps no revocation list. |
| Password reset | No reset token is created or stored. The reset- |
|   | password call carries the email and the security |
|   | answer and checks them against the stored hash |
|   | before the password is changed. |
| Data access | Member identified from the token only; every |
|   | profile query filters by that member id. |
| Transport and secrets HTTPS only; the JWT signing key (at least 256 bits) |   |
|   | and the connection string are kept in configuration |
|   | or secrets, never in source code. |
| Input safety | Server-side validation on every field; |
|   | parameterized queries through EF Core. |
| Performance | Email column indexed; reads use no-tracking |
|   | queries; no repeated queries per request. |
| Reliability | Multi-table writes in a transaction; global exception |
|   | handling returns the standard error shape. |
| Maintainability | Controllers, services and repositories separated; |
|   | dependency injection throughout. |


## 8. Test scenarios

| FR | Positive scenario | Negative scenarios |
| --- | --- | --- |
| FR-001 | Valid details, including address and | Duplicate email returns 409; missing |
|   | security answer, create a member | field (including address or security |
|   | and return 201. | answer), weak password or |
|   |   | mismatched passwords return 400. |
| FR-002 | Correct credentials return a token. Wrong password or unknown email |   |
|   |   | returns the same 401 message. |
| FR-003 | Registered email returns 200 with | Unknown email returns 404; invalid |
| step 1 | the security question. | email format returns 400. |
| FR-003 | Correct answer (any letter case, | Wrong answer returns 400. |
| step 2 | extra spaces ignored) returns 200 |   |
|   | and stores nothing. |   |
| FR-003 | Correct email and security answer | Wrong security answer or unknown |
| step 3 | with matching strong passwords | email returns 400 and the password is |
|   | reset the password. | unchanged, even when step 2 was |
|   |   | skipped; weak or mismatched |
|   |   | passwords return 400. |
| FR-004 | Valid token returns the member's | Missing, invalid or expired token |
|   | own profile with address and date of | returns 401; no password hash or |
|   | birth. | security answer hash in the response. |
| FR-005 | Valid changes, including a new | Invalid field returns 400; an attempt |
|   | address, are saved and returned. | to change email or another member's |
|   |   | data is ignored or rejected. |
| FR-006 | Correct current password and valid | Wrong current password returns 401; |
|   | new password succeed. | mismatch or reused password returns |
|   |   | 400. |
| FR-007 | Logout returns 200 and nothing is | The same token is still accepted until |
|   | stored on the server. | it expires (known limitation, section |
|   |   | 10). |


## 9. Traceability

| BR | FR | Endpoint(s) | Business rules |
| --- | --- | --- | --- |
|   |   |   | enforced |
| BR-001 FR-001 |   | register | RULE-001, 002, 003, |
|   |   |   | 013 |
| BR- | FR- | login | RULE-004, 005 |
| 002 | 002 |   |   |
| BR- | FR- | forgot-password, verify-security-answer, | RULE-007, 011 |
| 003 | 003 | reset-password |   |
| BR- | FR- | GET members/me | RULE-005, 006 |
| 004 | 004 |   |   |
| BR- | FR- | PUT members/me | RULE-002, 005, 006, |
| 005 | 005 |   | 013 |
| BR- | FR- | change-password | RULE-003, 010, 011 |
| 006 | 006 |   |   |
| BR- | FR- | logout | RULE-012 |
| 007 | 007 |   |   |

## 10. Assumptions and open items

- Email is the unique login identifier and cannot be changed through the profile endpoint.

- The access token lifetime (60 minutes) and the password rule are proposed defaults for the team to confirm.

- When the access token expires, the API returns 401 and the member must log in again to get a new token. There is no refresh token in v1.

- Password recovery stores no reset token: step 3 repeats the email and security answer and checks them again, so it is safe to call directly. Step 2 only lets the client show the wrong-answer error early.

- Update profile replaces the full education and employment lists; partial updates are not supported in v1.


- The security question is fixed ("What is your favourite vacation destination?"). The answer is set at registration and cannot be changed in v1.

- Open question, email enumeration: password recovery step 1 returns 404 for an unknown email, as requested, which lets a caller check whether an email is registered. The earlier draft returned the same message either way. The team should confirm this trade-off.

- Open question, guessing the answer: a vacation destination is easy to guess. Proposed: lock recovery for the member for 15 minutes after 5 wrong answers.

- Open question: should a password change or reset also invalidate the member's other active tokens? This needs server-side state, for example a TokensValidFrom column on Member checked against the token's iat.

- Known limitation, logout: with no RevokedToken table, logout cannot invalidate a token on the server. The token works until it expires (60 minutes), and the client must delete it.

- BRD impact: the BRD v1.0 does not list address or the security question. BR-001 and BR-003 and a new business rule for the security answer should be updated to match this FSD. RULE-008 and RULE-009 (reset token validity and single use) no longer apply, and RULE-012 (logout) needs rewording.

## 11. Conclusion

This FSD turns the seven business requirements into nine API endpoints with defined flows, request and response structures, validations, the data model, security rules and test scenarios needed to build and verify the module. It feeds the Process Flow Documentation, Database Design, API implementation and unit testing deliverables.
