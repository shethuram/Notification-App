9812345678# Notification Application Using 3-Tier Architecture

# Objective

The objective of this project is to develop a console-based Notification System using 3-Tier Architecture in C#.

The application allows users to:

* Add users
* Store user details
* Send Email notifications
* Send SMS notifications
* Validate notification rules
* Store notification history
* View all sent notifications

The project demonstrates:

* Object-Oriented Programming (OOP)
* Interfaces
* Polymorphism
* Encapsulation
* Custom Exceptions
* LINQ
* Repository Pattern
* Separation of Concerns
* 3-Tier Architecture

---

# Technologies Used

* C#
* .NET Console Application
* PostgreSQL
* ADO.NET
* Npgsql
* LINQ
* Regex Validation
* SQL
* Collections
* Repository Pattern

---

# 3-Tier Architecture

The application follows proper 3-Tier Architecture:

```text
Presentation Layer
        ↓
Business Logic Layer
        ↓
Data Access Layer
        ↓
PostgreSQL Database
```

````

---

# Folder Structure

```text
NotificationApp
│
├── Database
│   └── DbConnectionFactory.cs
│
├── Presentation
│   ├── Program.cs
│   └── ConsoleUI.cs
│
├── Models
│   ├── User.cs
│   └── Notification.cs
│
├── Enums
│   └── NotificationType.cs
│
├── Interfaces
│   ├── INotificationSender.cs
│   ├── IUserRepository.cs
│   └── INotificationRepository.cs
│
├── Repositories
│   ├── UserRepository.cs
│   └── NotificationRepository.cs
│
├── Services
│   ├── UserService.cs
│   └── NotificationService.cs
│
├── NotificationSenders
│   ├── EmailNotificationSender.cs
│   └── SmsNotificationSender.cs
│
├── Helpers
│   └── ValidationHelper.cs
│
└── Exceptions
    ├── InvalidEmailException.cs
    ├── InvalidPhoneException.cs
    ├── InvalidMessageException.cs
    └── UserNotFoundException.cs
````

```
├── InvalidEmailException.cs
├── InvalidPhoneException.cs
├── InvalidMessageException.cs
└── UserNotFoundException.cs
```

````

---

# Layer Explanation

# 1. Presentation Layer

## Files

```text
Program.cs
ConsoleUI.cs
````

## Responsibility

* Display console menu
* Take user input
* Show output
* Handle exceptions
* Call business layer services

---

# 2. Business Logic Layer

## Files

```text
UserService.cs
NotificationService.cs
EmailNotificationSender.cs
SmsNotificationSender.cs
```

## Responsibility

* Validate business rules
* Validate message length
* Validate email and phone
* Select notification sender
* Send notifications
* Apply notification rules

---

# 3. Data Access Layer

## Files

```text
UserRepository.cs
NotificationRepository.cs
DbConnectionFactory.cs
```

## Responsibility

* Connect to PostgreSQL
* Execute SQL queries
* Store users
* Store notifications
* Retrieve stored data
* Delete users

---

# Database Layer

## DbConnectionFactory.cs

Responsible for:

* storing connection string
* creating PostgreSQL connections
* centralizing DB connectivity

Uses:

```csharp
NpgsqlConnection
```

This prevents duplicate connection code across repositories.

---

# Features Implemented

# User Features

* Add User
* Search User
* Store User Details

---

# Notification Features

* Send Email Notification
* Send SMS Notification
* Store Notification History
* View Sent Notifications

---

# Validation Rules

The application applies the following business rules:

1. Message cannot be empty
2. Message should contain at least 5 characters
3. SMS should not exceed 160 characters
4. Email must be valid
5. Phone number must contain exactly 10 digits
6. Sent date is automatically generated
7. Notification sender is selected dynamically

---

# OOP Concepts Used

| Concept       | Usage                         |
| ------------- | ----------------------------- |
| Encapsulation | Models                        |
| Abstraction   | Interfaces                    |
| Polymorphism  | INotificationSender           |
| Inheritance   | Custom Exceptions             |
| Interface     | Repository & Sender Contracts |
| Composition   | Services using repositories   |

---

# Interfaces Used

## INotificationSender

Defines common notification behavior.

```csharp
void Send(User user, Notification notification);
```

Implemented by:

* EmailNotificationSender
* SmsNotificationSender

---

# Polymorphism

Runtime polymorphism is achieved using:

```csharp
INotificationSender sender;
```

The application dynamically decides which notification sender to use.

---

# Repository Pattern

Repositories are used to separate database operations from business logic.

The application uses PostgreSQL with ADO.NET.

---

## UserRepository

Responsible for:

* Add User
* Search User
* Delete User
* Get All Users

Uses SQL queries such as:

```sql
INSERT
SELECT
DELETE
```

---

## NotificationRepository

Responsible for:

* Save notifications
* Retrieve notification history

Stores notification data in PostgreSQL.

---

# PostgreSQL Database Design

# users Table

```sql
CREATE TABLE users
(
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    phone VARCHAR(10) UNIQUE NOT NULL
);
```

---

# notifications Table

```sql
CREATE TABLE notifications
(
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id),
    message TEXT NOT NULL,
    type VARCHAR(20) NOT NULL,
    sent_date TIMESTAMP NOT NULL
);
```

---

# Database Relationship

```text
One User
    ↓
Many Notifications
```

The `user_id` column inside `notifications` acts as a Foreign Key.

This ensures notifications belong only to valid users.

---

# LINQ Usage

LINQ is used for cleaner object handling and querying.

Example:

```csharp
users.FirstOrDefault()
```

Purpose:

* Cleaner syntax
* Easier searching
* Reduced loops

---

# ADO.NET Concepts Used

| Concept               | Purpose                       |
| --------------------- | ----------------------------- |
| NpgsqlConnection      | Database connection           |
| NpgsqlCommand         | Execute SQL queries           |
| NpgsqlDataReader      | Read data from DB             |
| ExecuteScalar         | Return single value           |
| ExecuteNonQuery       | INSERT/DELETE operations      |
| ExecuteReader         | Read multiple rows            |
| Parameterized Queries | Prevent SQL Injection         |
| using                 | Automatic connection disposal |

---

# Custom Exceptions

The project uses custom exceptions for meaningful error handling.

## Exceptions Created

* InvalidEmailException
* InvalidPhoneException
* InvalidMessageException
* UserNotFoundException

---

# Why Custom Exceptions?

Instead of:

```csharp
throw new Exception("Invalid Email")
```

we use:

```csharp
throw new InvalidEmailException();
```

Benefits:

* Cleaner code
* Better debugging
* Meaningful errors
* Industry-standard practice

---

# Application Flow

The application follows this execution flow:

```text
ConsoleUI
    ↓
Services
    ↓
Repositories
    ↓
PostgreSQL Database
```

---

# Add User Flow

```text
ConsoleUI
    ↓
UserService
    ↓
ValidationHelper
    ↓
UserRepository
```

---

# Send Notification Flow

```text
ConsoleUI
    ↓
NotificationService
    ↓
Validate Message Rules
    ↓
Select Notification Sender
    ↓
Send SMS/Email
    ↓
NotificationRepository
    ↓
INSERT INTO notifications
```

````

---

# Why Users Are Stored

Users are stored in PostgreSQL because notifications require:

- Email Address
- Phone Number
- User Identity

Instead of entering these details repeatedly:

- users are added once
- stored permanently in database
- reused while sending notifications
- linked with notification history

This creates proper relational database structure.

---

# Exception Handling Flow

The application uses:

```csharp
try-catch
````

inside the infinite menu loop.

If an exception occurs:

* application does NOT crash
* error message is displayed
* loop continues
* menu appears again

---

# Connected vs Disconnected Architecture

The application mainly follows:

```text
Disconnected Architecture
```

because:

* connections open only when needed
* query executes
* connection closes immediately

Example flow:

```text
Open Connection
    ↓
Execute Query
    ↓
Read Data
    ↓
Close Connection
```

This is efficient and scalable for CRUD applications.

---

# Foreign Key Constraint

The `notifications.user_id` column references:

```text
users.id
```

This ensures:

* notifications belong to valid users
* invalid user references are blocked
* database integrity is maintained

---

# PostgreSQL Sequence Behavior

The project uses:

```sql
SERIAL
```

for auto-increment IDs.

Important behavior:

```sql
TRUNCATE TABLE notifications;
```

removes rows but does NOT reset ID sequence.

To reset IDs:

```sql
TRUNCATE TABLE notifications RESTART IDENTITY;
```

This resets auto-increment counters back to 1.

---

# Advantages of This Architecture

## Separation of Concerns

Each layer has a specific responsibility.

---

## Maintainability

Code becomes easier to manage and modify.

---

## Scalability

New notification types like WhatsApp can be added easily.

---

## Reusability

Services and repositories can be reused in future applications.

---

## Cleaner Code

Business logic is separated from UI logic.

---




