

Database Design: Member Details and Login
## Flow
## Nov 30, 2026 ·  @chetna
## Overview
The database has three tables: Member, which holds the login and profile data, and
Education and Employment, which each hold many rows per member. It implements the
data model in section 4 of the FSD v1.1 (Member Details and Login Flow, ASP.NET Core
Web API with EF Core).
ER diagram
Education and Employment each hold a MemberId foreign key, so one member can have
many of each.
ER diagram · 3 entities, 2 one-to-many links
Database Design: Member Details and Login Flow


Table definitions
Types are proposed for SQL Server. Length rules such as "2-50 characters" and the
password strength rule are checked by the API; the column lengths below are the upper
limits.
## Member
ColumnTypeNullConstraints
MemberIdintNoPrimary key, identity
FirstNamenvarchar(50)No
LastNamenvarchar(50)No
Emailnvarchar(100)NoUnique index; login identifier, not
changeable
PasswordHashnvarchar(255)NoHash only; never exposed
DateOfBirthdateNoMust be in the past (API rule)
Phonenvarchar(15)No10-15 digits
AddressLine1nvarchar(100)No
AddressLine2nvarchar(100)YesOptional
Citynvarchar(50)No
Statenvarchar(50)No
Countrynvarchar(50)No
PostalCodenvarchar(10)No4-10 letters or digits
SecurityAnswerHashnvarchar(255)NoSalted hash of the trimmed, lower-cased
answer; never exposed
CreatedAtdatetime2NoSet on insert
UpdatedAtdatetime2NoSet on every update
Database Design: Member Details and Login Flow


## Education
## Employment
Relationships and indexes
Every Education and Employment row belongs to exactly one member and is deleted with
that member.
ColumnTypeNullConstraints
EducationIdintNoPrimary key, identity
MemberIdintNoForeign key to Member, delete cascade
Degreenvarchar(100)No
Institutionnvarchar(150)No
YearOfPassingsmallintNo
Gradenvarchar(20)NoPercentage or grade, stored as text
ColumnTypeNullConstraints
EmploymentIdintNoPrimary key, identity
MemberIdintNoForeign key to Member, delete cascade
Companynvarchar(100)No
Designationnvarchar(100)No
StartDatedateNo
EndDatedateYesOptional
ParentChildCardinalityForeign keyOn delete
MemberEducationOne to manyEducation.MemberIdCascade
MemberEmploymentOne to manyEmployment.MemberIdCascade
Database Design: Member Details and Login Flow


Updating a profile replaces the full Education and Employment lists, so the API deletes
the member's old rows and inserts the new ones in one transaction.
SQL script
Proposed create-table statements for SQL Server. If the team uses EF Core migrations,
these come from the entity classes and this script is the reference.
CREATE TABLE Member (
MemberId           INT IDENTITY(1,1) PRIMARY KEY,
FirstName          NVARCHAR(50)  NOT NULL,
LastName           NVARCHAR(50)  NOT NULL,
Email              NVARCHAR(100) NOT NULL,
PasswordHash       NVARCHAR(255) NOT NULL,
DateOfBirth        DATE          NOT NULL,
Phone              NVARCHAR(15)  NOT NULL,
AddressLine1       NVARCHAR(100) NOT NULL,
AddressLine2       NVARCHAR(100) NULL,
City               NVARCHAR(50)  NOT NULL,
State              NVARCHAR(50)  NOT NULL,
Country            NVARCHAR(50)  NOT NULL,
PostalCode         NVARCHAR(10)  NOT NULL,
SecurityAnswerHash NVARCHAR(255) NOT NULL,
CreatedAt          DATETIME2     NOT NULL,
UpdatedAt          DATETIME2     NOT NULL
## );
CREATE UNIQUE INDEX UX_Member_Email ON Member (Email);
IndexTableColumnPurpose
UX_Member_EmailMemberEmailUnique; enforces one account
per email and speeds up login
and recovery lookups
IX_Education_MemberIdEducationMemberIdLoads a member's education list
for the profile
IX_Employment_MemberIdEmploymentMemberIdLoads a member's employment
list for the profile
Database Design: Member Details and Login Flow


CREATE TABLE Education (
EducationId   INT IDENTITY(1,1) PRIMARY KEY,
MemberId      INT           NOT NULL,
Degree        NVARCHAR(100) NOT NULL,
Institution   NVARCHAR(150) NOT NULL,
YearOfPassing SMALLINT      NOT NULL,
Grade         NVARCHAR(20)  NOT NULL,
CONSTRAINT FK_Education_Member FOREIGN KEY (MemberId)
REFERENCES Member (MemberId) ON DELETE CASCADE
## );
CREATE INDEX IX_Education_MemberId ON Education (MemberId);
CREATE TABLE Employment (
EmploymentId INT IDENTITY(1,1) PRIMARY KEY,
MemberId     INT           NOT NULL,
Company      NVARCHAR(100) NOT NULL,
Designation  NVARCHAR(100) NOT NULL,
StartDate    DATE          NOT NULL,
EndDate      DATE          NULL,
CONSTRAINT FK_Employment_Member FOREIGN KEY (MemberId)
REFERENCES Member (MemberId) ON DELETE CASCADE
## );
CREATE INDEX IX_Employment_MemberId ON Employment (MemberId);
Assumptions and open questions
The FSD does not name a database engine; SQL Server is assumed here. Types change
slightly for PostgreSQL or MySQL (for example
text
## ,
timestamp
## ).
Column types and lengths for Education and Employment, and the 255-character
length of the two hash columns, are proposals for the team to confirm.
Email is the unique login identifier and cannot be changed through the profile
endpoint.
Education and Employment have no audit columns (CreatedAt, UpdatedAt) because
the FSD does not ask for them.
Open question: should the system limit how many education or employment rows a
member can have? : No
Database Design: Member Details and Login Flow


Open question: the FSD proposes locking recovery for 15 minutes after 5 wrong
answers. That needs a place to count failed attempts, for example two extra columns
on Member. It is not in the schema above until the team confirms the rule. : No locking recovery needed ,just let the user try again later if the answers fails

