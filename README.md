README.md# Notification Application Using 3-Tier Architecture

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
* LINQ
* Regex Validation
* Collections (Dictionary & List)

---

# 3-Tier Architecture

The application follows proper 3-Tier Architecture:

```text
Presentation Layer
        ↓
Business Logic Layer
        ↓
Data Access Layer
```

---

# Folder Structure

```text
NotificationApp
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
```

---

# Layer Explanation

# 1. Presentation Layer

## Files

```text
Program.cs
ConsoleUI.cs
```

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
```

## Responsibility

* Store users
* Store sent notifications
* Retrieve stored data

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

Repositories are used for in-memory data storage.

## UserRepository

Uses:

```csharp
Dictionary<string, User>
```

Stores user information.

---

## NotificationRepository

Uses:

```csharp
List<Notification>
```

Stores notification history.

---

# LINQ Usage

LINQ is used to search users efficiently.

Example:

```csharp
_users.Values.FirstOrDefault()
```

Purpose:

* Cleaner code
* Easier searching
* Reduced loops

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
Validate Message
    ↓
Select Notification Sender
    ↓
Send Notification
    ↓
NotificationRepository
```

---

# Why Users Are Stored

Users are stored because notifications require:

* Email Address
* Phone Number

Instead of entering these details every time:

* users are added once
* stored in memory
* reused later while sending notifications

---

# Exception Handling Flow

The application uses:

```csharp
try-catch
```

inside the menu loop.

If an exception occurs:

* the application does NOT crash
* error message is displayed
* menu is shown again

---

# Example Error Handling

```text
ERROR: Invalid email format
```

The application continues running safely.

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

