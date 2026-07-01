# 🛒 WebsiteBanHang
**The Modern E-Commerce Foundation on ASP.NET Core 9.0**

![.NET Version](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-9.0-388E3C?style=for-the-badge&logo=nuget)
![ASP.NET Core Identity](https://img.shields.io/badge/Identity-Secure-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-Educational-green?style=for-the-badge)

WebsiteBanHang is a full-featured, enterprise-ready e-commerce web application engineered with the latest **ASP.NET Core 9.0 MVC** architecture. Designed for both seamless customer shopping experiences and robust administrative control, this project serves as a comprehensive boilerplate for modern .NET web development.

---

## 🌟 Why WebsiteBanHang?

- **Built for Scale:** Leverages the Repository Pattern and MVC architecture for clean separation of concerns.
- **Secure by Default:** Integrates ASP.NET Core Identity for robust authentication and Role-Based Access Control (RBAC).
- **Modern Stack:** Harnesses the power of .NET 9.0 and Entity Framework Core 9.0, supporting both SQL Server and SQLite.

---

## ✨ Core Features

### 🛍️ Customer Experience
- **Dynamic Product Catalog:** Intuitive product browsing with category filtering and high-quality image rendering.
- **Real-Time Shopping Cart:** Seamlessly add, remove, and modify item quantities.
- **Frictionless Authentication:** Secure user registration and login workflows.

### 🔐 Administrative Control (`/Admin`)
- **Inventory Management:** Full CRUD (Create, Read, Update, Delete) capabilities for products.
- **Taxonomy & Categories:** Structure inventory into logical, easy-to-navigate hierarchies.
- **Access Management:** Ensure backend dashboards remain secure with strict RBAC rules.

---

## 🏗️ Architecture & Structure

The codebase is organized following standard MVC paradigms coupled with the Repository Pattern, ensuring maintainability and testability.

```text
WebsiteBanHang/
├── Areas/              # Isolated routing modules (e.g., Admin Dashboard, Identity)
├── Controllers/        # HTTP request handlers and business logic coordination
├── Models/             # Domain entities and EF Core database schemas
├── Repositories/       # Data Access Layer abstracting EF Core operations
├── Views/              # Razor templates for responsive user interfaces
├── Migrations/         # EF Core database schema versioning
├── wwwroot/            # Static assets (CSS, JS, Images, Bootstrap)
└── Program.cs          # Application entry point & Dependency Injection setup
```

---

## 🚀 Getting Started

Follow these steps to deploy the application locally in minutes.

### 📋 Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)

### 💻 Installation Guide

1. **Clone the Repository:**
   ```bash
   git clone <repository-url>
   cd WebsiteBanHang
   ```

2. **Restore Dependencies:**
   ```bash
   dotnet restore
   ```

3. **Configure the Environment:**
   > [!IMPORTANT]
   > For security, the active `appsettings.json` is excluded from version control. You must generate it from the provided template.

   Initialize your local configuration:
   ```bash
   cd WebsiteBanHang
   cp appsettings.json.exam appsettings.json
   ```
   *Edit `appsettings.json` and inject your SQL Server credentials into the `DefaultConnection` string.*

4. **Initialize the Database:**
   Apply EF Core migrations to build the schema:
   ```bash
   dotnet ef database update
   ```

5. **Launch the Application:**
   ```bash
   dotnet build
   dotnet run
   ```
   *The application will boot on `http://localhost:5000` or `https://localhost:5001`.*

---

## 🧹 Maintenance Utilities

A cleanup script is included to sanitize the project directory (ideal before zipping or submitting code).

**macOS / Linux:**
```bash
./cleanup.sh
```
> [!NOTE]
> This command safely purges `bin/`, `obj/`, `.vs/`, and macOS `.DS_Store` artifacts without touching source code.

---

## 👨‍💻 About the Author

**Nguyễn Ngọc Tình**
- **ID:** 2380614851
- **Context:** Web Programming (Lập Trình Web) - Semester II, Year 3
- **Contact:** [nguyenngoctinh011258@gmail.com](mailto:nguyenngoctinh011258@gmail.com) | [Facebook](https://www.facebook.com/nguyen.tinh.754402)

---
*Developed for educational purposes under the Web Programming curriculum.*
