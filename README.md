# 🛒 WebsiteBanHang - E-Commerce Solution

A modern, robust e-commerce web application built using **ASP.NET Core MVC**. This project provides a full-featured platform for managing products, categories, and a seamless shopping experience for customers.

---

## 👤 Author Information
- **Full Name:** Nguyễn Ngọc Tình
- **Student ID:** 2380614851
- **Project Context:** HKII - Năm 3 | Lập Trình Web (Buổi 3)

---

## 🚀 Features

### 🛍️ For Customers
- **Product Catalog:** Browse products by category with high-quality images and detailed descriptions.
- **Shopping Cart:** Add, remove, and update item quantities in a dynamic shopping cart.
- **Search & Filter:** Easily find products based on categories.

### 🔐 For Administrators
- **Admin Dashboard:** Located in the `Admin` area for comprehensive site management.
- **Product Management:** CRUD operations for products (Create, Read, Update, Delete).
- **Category Management:** Organize products into logical categories.
- **Identity System:** Secure authentication and authorization using ASP.NET Core Identity.

---

## 🛠️ Tech Stack
- **Framework:** [ASP.NET Core 8.0/9.0 MVC](https://dotnet.microsoft.com/en-us/apps/aspnet/mvc)
- **Database ORM:** Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Pages, HTML5, CSS3, JavaScript
- **Styling:** Bootstrap (integrated in `wwwroot`)

---

## 📂 Project Structure
```text
WebsiteBanHang/
├── Areas/              # Specialized modules (Admin, Identity)
├── Controllers/        # Business logic handlers
├── Models/             # Data structures and entities
├── Views/              # UI templates (Razor)
├── Repositories/       # Data access layer
├── Migrations/         # Database schema versions
├── wwwroot/            # Static assets (images, css, js)
└── Program.cs          # Application entry point & configuration
```

---

## 🏁 Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) installed.
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or LocalDB.

### Installation & Run
1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   ```
2. **Navigate to the project directory:**
   ```bash
   cd WebsiteBanHang
   ```
3. **Restore dependencies:**
   ```bash
   dotnet restore
   ```
4. **Build the project:**
   ```bash
   dotnet build
   ```
5. **Run the application:**
   ```bash
   dotnet run --project WebsiteBanHang
   ```
   The app will typically be available at `https://localhost:5001` or `http://localhost:5000`.

---

## 🧹 Maintenance
To keep the project lightweight, use the included cleanup script:
1. **Run the cleanup script:**
   ```bash
   ./cleanup.sh
   ```
   *This will remove `bin/`, `obj/`, `.vs/`, and `.DS_Store` files.*

---

## 📝 License
This project is for educational purposes as part of the Web Programming course.
