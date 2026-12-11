# Contacts Management System

<p align="center">   <img src="assets/dashboard.png" width="85%" alt="Main Dashboard"> </p>

<p align="center">   A desktop application for managing and organizing contact information. </p>

---

## 1. Project Overview

The **Contacts Management System** is a desktop application developed using C# and .NET Windows Forms, with SQL Server as its database management system.

The application provides a user-friendly interface for managing contact information. It allows users to create, view, update, delete, and search contacts while maintaining their personal details and profile pictures.

The project demonstrates the practical application of object-oriented programming, database connectivity, and multi-layer software architecture.

## 2. Application Screenshots

### Main Dashboard

<p align="center">
&#x20; <img src="assets/dashboard.png" width="85%" alt="Main Dashboard">
</p>

### Add / Edit Contact

<p align="center">   <img src="assets/add-edit-contact.png" width="85%" alt="Add and Edit Contact Interface"> </p>

## 3. Features

- **Contact Management:** Add, view, edit, and delete contacts.
- **Contact Search:** Search for contacts using available criteria.
- **Personal Information:** Manage first name, last name, email, phone number, address, and date of birth.
- **Country Selection:** Associate each contact with a country.
- **Profile Pictures:** Add, display, change, and remove contact images.
- **Data Persistence:** Store and retrieve contact information using SQL Server.

## 4. Technologies Used

| Technology         | Purpose                                     |
| ------------------ | ------------------------------------------- |
| C#                 | Main programming language                   |
| .NET Windows Forms | Desktop application framework               |
| SQL Server         | Relational database management              |
| ADO.NET            | Database connectivity and data access       |
| Guna UI 2          | User interface components and customization |
| Visual Studio      | Development environment                     |

## 5. Application Architecture

The application follows a three-tier architecture, separating the main responsibilities into three layers.

### Presentation Layer

Responsible for the graphical user interface, Windows Forms, and user interactions.

### Business Logic Layer

Responsible for application logic and processing contact and country operations.

### Data Access Layer

Responsible for database communication and executing data operations through ADO.NET.

This architecture improves code organization, maintainability, and separation of concerns.

## 6. Database Design

The application uses a SQL Server database named `ContactsDB`.

### Contacts Table

| Column      | Description                                 |
| ----------- | ------------------------------------------- |
| ContactID   | Unique contact identifier (Primary Key)     |
| FirstName   | Contact's first name                        |
| LastName    | Contact's last name                         |
| Email       | Email address                               |
| Phone       | Phone number                                |
| Address     | Contact's address                           |
| DateOfBirth | Date of birth                               |
| CountryID   | Associated country identifier (Foreign Key) |
| ImagePath   | Path to the contact's profile picture       |

### Countries Table

Stores country information and provides the country references associated with contacts.

**Relationship:** One country can be associated with multiple contacts (One-to-Many).

## 7. Project Installation and Setup

### Prerequisites

- Windows operating system.
- Visual Studio with the .NET desktop development workload.
- SQL Server.
- SQL Server Management Studio (SSMS).
- Guna UI 2 library.

### Installation Steps

**Step 1: Clone the repository**

```bash
git clone https://github.com/hafsaharmouzi-cmd/ContactsSolution
```

**Step 2: Open the project**

Open the solution file `ContactsSolution.sln` using Visual Studio.

**Step 3: Configure the database**

- Create or restore the `ContactsDB` database.
- Create the required `Contacts` and `Countries` tables.
- Execute the SQL initialization script if included in the repository.

**Step 4: Configure the connection string**

Update the database connection string to match your SQL Server instance.

**Step 5: Configure image resources**

Ensure that the required image resources are available and that image paths are correctly configured.

**Step 6: Build and run**

Build the solution and run the application from Visual Studio.

## 8. Architecture Diagram

The following diagram illustrates the three-tier architecture and the interaction between the application layers and the database.

```text
┌──────────────────────────────────────┐
│         PRESENTATION LAYER           │
│                                      │
│        C# Windows Forms              │
│        Guna.UI2 Components           │
│                                      │
│        User Interface                │
└──────────────────┬───────────────────┘
                   │
                   ▼
┌──────────────────────────────────────┐
│         BUSINESS LOGIC LAYER         │
│                                      │
│        Business Rules                │
│        Validation                    │
│        Contact Operations            │
└──────────────────┬───────────────────┘
                   │
                   ▼
┌──────────────────────────────────────┐
│          DATA ACCESS LAYER           │
│                                      │
│        Database Operations           │
│        CRUD Implementation           │
│        Data Retrieval                │
└──────────────────┬───────────────────┘
                   │
                   ▼
              ┌──────────┐
              │ DATABASE │
              │          │
              │ SQL      │
              │ Server   │
              └──────────┘
```

## 9. Future Enhancements

- Advanced contact filtering and sorting.
- Import and export contacts.
- Export contact information to PDF and Excel.
- Improved input validation and error handling.
- User authentication and authorization.
- Database backup and restore functionality.

## 10. Author

Hafssa Harmouzi

C# Windows Forms Desktop Application Project

---

\<p align="center">
&#x20; Developed using C#, .NET Windows Forms, and SQL Server.
\</p>
