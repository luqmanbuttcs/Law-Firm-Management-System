# Law Firm Management System

A comprehensive, 3-tier C# Windows Forms desktop application designed to streamline operations for a modern law firm. The system handles Client Management, Lawyer Assignments, Case Tracking, Hearing Schedules, Document Uploadds, and Invoicing, featuring role-based access control and detailed management reports.

---

## 📂 Project Folder Structure

```text
LawFirmManagementSystem/
├── Database/
│   └── Schema.sql                  # Complete SQL Server database schema and seed data
├── LawFirm.Core/                   # Business Logic (BLL) & Data Access (DAL) Layers
│   ├── BL/                         # Business Logic Objects (Models)
│   │   ├── AdminBL.cs
│   │   ├── CaseBL.cs
│   │   ├── ClientBL.cs
│   │   ├── DocumentBL.cs
│   │   ├── HearingBL.cs
│   │   ├── InvoiceBL.cs
│   │   ├── LawyerBL.cs
│   │   ├── ReceptionistBL.cs
│   │   └── UserBL.cs               # Base class for role-based users
│   ├── DL/                         # Data Access Implementations
│   │   ├── DB/                     # SQL Server Repositories
│   │   │   ├── CaseRepositoryDB.cs
│   │   │   ├── ClientRepositoryDB.cs
│   │   │   ├── DocumentRepositoryDB.cs
│   │   │   ├── HearingRepositoryDB.cs
│   │   │   ├── InvoiceRepositoryDB.cs
│   │   │   ├── LawyerRepositoryDB.cs
│   │   │   ├── ReportsRepositoryDB.cs
│   │   │   └── UserRepositoryDB.cs
│   │   └── FH/                     # File Handling Repositories
│   │       └── DocumentStorageFH.cs
│   ├── Interfaces/                 # Repository Contracts
│   │   ├── ICaseRepository.cs
│   │   ├── IClientRepository.cs
│   │   ├── IDocumentRepository.cs
│   │   ├── IDocumentStorageService.cs
│   │   ├── IHearingRepository.cs
│   │   ├── IInvoiceRepository.cs
│   │   ├── ILawyerRepository.cs
│   │   ├── IReportsRepository.cs
│   │   └── IUserRepository.cs
│   └── Utility/
│       ├── Configuration.cs        # Database connection manager
│       └── Validations.cs          # Centralized business validations
├── LawFirm.Tests/                  # Unit Testing Project
│   └── BLTests/
│       └── ValidationTests.cs      # Core business rule test cases
├── LawFirm.UI/                     # Presentation Layer (Windows Forms)
│   ├── App.config                  # DB Connection strings
│   ├── Program.cs                  # Application entry point
│   ├── Utility/
│   │   ├── ObjectHandler.cs        # Dependency Injection / Service Locator
│   │   └── Session.cs              # Global State management for logged-in user
│   └── Forms/                      # User Interface Screens
│       ├── AdminUI/                # Admin Dashboards
│       ├── CaseUI/                 # Case Management Forms
│       ├── ClientUI/               # Client Dashboards & Management
│       ├── DocumentUI/             # Document Uploadds & Viewers
│       ├── HearingUI/              # Hearing Schedulers
│       ├── InvoiceUI/              # Billing & Invoicing Forms
│       ├── LawyerUI/               # Lawyer Management
│       ├── ReceptionistUI/         # Front-desk operations
│       ├── ReportsUI/              # Analytics & Charts
│       ├── SearchUI/               # Global Search functionality
│       ├── SignInForm.cs
│       ├── SignUpForm.cs
│       └── MainMenuForm.cs         # Role-based dashboard router
└── README.md                       # Project documentation
```

---

## 🏗️ Architecture & Design Patterns

The project follows a strict **3-Tier Architecture**:
1.  **Presentation Layer (`LawFirm.UI`)**: WinForms responsible exclusively for UX/UI.
2.  **Business Logic Layer (`LawFirm.Core/BL`)**: Contains the domain objects, core entities, and centralized validations.
3.  **Data Access Layer (`LawFirm.Core/DL`)**: Handles SQL Server queries, abstracting database interactions behind interfaces.

### Design Patterns Used
*   **Repository Pattern**: Database operations are abstracted away from the UI. For example, `IUserRepository` defines what can be done, while `UserRepositoryDB` implements the SQL statements.
*   **Dependency Injection (Service Locator Pattern)**: `ObjectHandler.cs` is used to inject dependencies into UI forms (e.g., `ObjectHandler.GetUserRepository()`). This decouples the UI from concrete database classes.
*   **Factory Method**: `MainMenuForm.OpenDashboard(UserBL user)` acts as a factory, evaluating the user's role and instantiating the correct dashboard (`AdminDashboardForm`, `ClientDashboardForm`, etc.).

---

## 🧬 Object-Oriented Programming (OOP) Principles

The application heavily utilizes the four pillars of OOP:

### 1. Inheritance
Used to create a strict hierarchy of user roles, preventing code duplication for shared attributes.
*   **Example**: `ClientBL`, `LawyerBL`, `AdminBL`, and `ReceptionistBL` all inherit from the base `UserBL` class. They inherit fields like `UserID`, `Name`, and `Email`, but add their own specific fields (e.g., `ClientBL` adds `CNIC`, `LawyerBL` adds `Specialization`).

### 2. Polymorphism
The application processes derived classes through their base references and overrides specific behaviors.
*   **Example**: The `UserBL` class contains a `GetRole()` method. The derived `LawyerBL` class sets its role specifically to `"Lawyer"`. The `MainMenuForm` router uses polymorphism by accepting a generic `UserBL` parameter and calling `.GetRole()` to dynamically determine which dashboard to launch.

### 3. Encapsulation
Protecting the internal state of objects by restricting direct access to fields, using Getters/Setters instead.
*   **Example**: Inside `CaseBL.cs`, the `status` string is kept `private`. The rest of the application must use `GetStatus()` or `SetStatus(string newStatus)`. This allows the class to reject invalid statuses (like "Pending") before modifying the data.

### 4. Abstraction (Interfaces)
Hiding the complex reality while exposing only the necessary parts.
*   **Example**: Forms interact with `IDocumentStorageService` rather than a concrete file-handler. The UI calls `SaveFile(filePath)`, completely unaware if the file is being saved to a local drive, an AWS S3 bucket, or a database blob.

---

## 📏 SOLID Principles Applied

### S - Single Responsibility Principle (SRP)
Every class has exactly one reason to change.
*   **Example**: The `SignInForm.cs` is *only* responsible for displaying the login screen and capturing user input. It delegates input validation to `Validations.cs` and delegates database querying to `UserRepositoryDB.cs`. 

### O - Open/Closed Principle (OCP)
Software entities should be open for extension, but closed for modification.
*   **Example**: The `ObjectHandler` relies on interfaces. If the law firm decides to switch from SQL Server to an Oracle Database, a new `UserRepositoryOracle` class can be created that implements `IUserRepository`, without having to modify a single line of code in the UI.

### L - Liskov Substitution Principle (LSP)
Objects of a superclass should be replaceable with objects of its subclasses without breaking the application.
*   **Example**: Because `LawyerBL` and `ClientBL` perfectly substitute `UserBL`, methods like `ObjectHandler.GetUserRepository().AddUser(UserBL user)` seamlessly accept both clients and lawyers.

### I - Interface Segregation Principle (ISP)
No client should be forced to depend on methods it does not use.
*   **Example**: Instead of one massive `ILawFirmRepository`, the system splits repositories into specific domains (`IInvoiceRepository`, `ICaseRepository`, `ILawyerRepository`). Forms only load the exact interfaces they need.

### D - Dependency Inversion Principle (DIP)
High-level modules should not depend on low-level modules. Both should depend on abstractions.
*   **Example**: UI Forms do not instantiate `new CaseRepositoryDB()`. Instead, they depend on the `ICaseRepository` abstraction. This allows easy mocking and unit testing without requiring a live database connection.

---

## 🎨 UI/UX Polish
- **Standardized Typography**: `Segoe UI, 9.75pt` across all 19 forms for a modern, crisp look.
- **Visual Feedback**: Built-in `try-catch` architectures globally capture DB failures, while rigorous `Cursors.WaitCursor` implementations provide asynchronous user feedback during data loads.
- **Accessibility**: Comprehensive `ToolTip` integrations guide users through grid actions and complex inputs.
