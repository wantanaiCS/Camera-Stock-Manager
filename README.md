# 📷 CameraStock Manager

> A console-based inventory management system for camera equipment, built in C# to demonstrate core Object-Oriented Programming principles and enterprise-grade software design patterns.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Status](https://img.shields.io/badge/Status-In_Development-yellow?style=for-the-badge)

---

## 📖 Overview

**CameraStock Manager** is a learning project built to simulate a real-world inventory management system for a camera equipment business. It was developed in **8 structured phases**, progressively introducing core C# and OOP concepts — from basic domain modeling to full database integration.

The goal of this project is to practice writing **clean, maintainable, and scalable** code the way it would be structured in a professional/enterprise environment, rather than a simple "toy" console app.

---

## ✨ Key Features

- 📦 Add, update, delete, and search camera stock items
- 🗂️ Categorize items by type (e.g., Body, Lens, Accessory) using inheritance and polymorphism
- 🧱 Data access layer built with the **Repository Pattern**, decoupling business logic from data storage
- 💾 Persistent storage via **SQL Server**
- 🖥️ Interactive **Console UI** for CRUD operations
- ✅ Input validation and error handling for real-world reliability

---

## 🏗️ Architecture & Concepts Demonstrated

This project was intentionally structured to demonstrate the following OOP and software design concepts:

| Concept | How it's applied |
|---|---|
| **Domain Modeling** | Camera equipment modeled as classes reflecting real business entities |
| **Inheritance** | Base `CameraItem` class extended by specific item types (e.g., `CameraBody`, `Lens`) |
| **Polymorphism** | Shared behavior overridden per item type (e.g., display info, pricing rules) |
| **Encapsulation** | Private fields with controlled access via properties |
| **Repository Pattern** | Abstracts data access logic, making the system easier to test and maintain |
| **Separation of Concerns** | Clear separation between Domain, Repository, and UI layers |

---

## 🛠️ Tech Stack

- **Language:** C# (.NET)
- **Database:** Microsoft SQL Server
- **Data Access:** Repository Pattern (ADO.NET / raw SQL)
- **Interface:** Console Application (CLI)
- **IDE:** Visual Studio

---

## 📁 Project Structure

```
CameraStockManager/
│
├── Domain/              # Entity classes (CameraItem, CameraBody, Lens, etc.)
├── Repository/           # Data access layer (Interfaces + SQL implementations)
├── UI/                   # Console menu & user interaction logic
├── Data/                 # Database connection & SQL scripts
└── Program.cs             # Application entry point
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) installed
- SQL Server (LocalDB or full instance)

### Setup

1. Clone the repository
   ```bash
   git clone https://github.com/wantanaiCS/InventoryManagementSystem.git
   cd InventoryManagementSystem
   ```

2. Update the connection string in `appsettings.json` to match your local SQL Server instance

3. Run the database setup script (located in `/Data`) to create the required tables

4. Build and run the project
   ```bash
   dotnet run
   ```

---

## 🧭 Development Phases

This project was built incrementally across 8 phases:

1. **Domain Modeling** — Defining core entity classes
2. **Inheritance & Polymorphism** — Modeling item type hierarchies
3. **Encapsulation & Validation** — Enforcing data integrity
4. **Repository Pattern** — Abstracting data access
5. **In-Memory Data Store** — Early testing without a database
6. **Console UI** — Building the interactive menu system
7. **SQL Server Integration** — Connecting to a real database
8. **Refinement & Error Handling** — Polishing edge cases and usability

---

## 📌 Roadmap / Future Improvements

- [ ] Add unit tests for repository layer
- [ ] Migrate to Entity Framework Core
- [ ] Add reporting/export feature (e.g., CSV export)
- [ ] Convert to ASP.NET Core Web API

---

## 👤 Author

**Wantanai Kingsai**
📧 wantanai.cs@gmail.com
🔗 [GitHub Profile](https://github.com/wantanaiCS)

---

<p align="center"><i>Built as part of a structured C#/.NET learning journey 🚀</i></p>
