# 🏪 Store Management System

A desktop application built for a real electronics retail client to manage daily store operations — inventory, sales invoices, purchase invoices, and daily reports. Runs fully offline with no internet connection required.

---

## 📸 Features

| Feature | Description |
|---|---|
| 🔐 Login & Roles | Two roles: **Admin** (full access) and **Staff** (sales only) |
| 📦 Inventory | Add, edit, and soft-delete products with low-stock alerts |
| 🧾 Sales Invoice | Create invoices with searchable product picker, discount %, and receipt printing |
| 🛒 Purchase Invoice | Record supplier purchases — automatically updates stock quantities |
| 📋 Invoice History | Browse all invoices by date range, reprint any receipt |
| 📈 Daily Report | Financial summary for any date — total sales, purchases, and net profit |
| 🖨️ Print / PDF | Print any receipt or daily report, or save as PDF via Windows print dialog |

---

## 🏗️ Architecture

This project follows **Clean Architecture** with three layers:

```
StoreApp/
├── Core/          → Business logic (Models, Interfaces, Services)
├── Data/          → Database layer (EF Core, SQLite, Repositories)
└── WPF/           → Desktop UI (Views, Pages, Dialogs)
```

**Why Clean Architecture?**
Each layer has one responsibility and depends only on the layer below it. This means the business logic in `Core` knows nothing about the database or the UI — making the code easier to test, maintain, and extend.

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Language | C# / .NET 8 |
| UI Framework | WPF (Windows Presentation Foundation) |
| ORM | Entity Framework Core 8 |
| Database | SQLite (local file — no server needed) |
| Auth | BCrypt password hashing |
| DI Container | Microsoft.Extensions.DependencyInjection |
| Deployment | Self-contained `.exe` (no .NET installation required on client machine) |

---

## 🚀 Getting Started

### Prerequisites
- Windows 10 or later
- Visual Studio 2022 with **.NET desktop development** workload

### Run Locally

```bash
git clone https://github.com/your-username/StoreApp.git
cd StoreApp
```

Open `StoreApp.sln` in Visual Studio, set `WPF` as the startup project, and press **F5**.

The database file (`store.db`) is created automatically on first run with a default admin account.

### Default Credentials

| Username | Password | Role |
|---|---|---|
| Amro | admin123 | Admin |

> ⚠️ Change the default password before deploying to a client.

---

## 📂 Project Structure

```
Core/
├── Models/              → Product, SalesInvoice, PurchaseInvoice, User ...
├── Interfaces/
│   ├── IRepo/           → Repository contracts
│   └── IService/        → Service contracts
└── Services/            → Business logic implementations

Data/
├── Data/
│   ├── StoreDBContext.cs
│   └── Migrations/
└── Repo/                → EF Core repository implementations

WPF/
├── App.xaml             → Global styles + DI setup
├── Helpers/
│   ├── SessionService.cs    → Holds the logged-in user across the session
│   └── NavigationService.cs → Controls page navigation inside MainWindow
├── Views/
│   ├── LoginWindow
│   ├── MainWindow        → Shell with sidebar + content frame
│   ├── Pages/            → One page per feature (Dashboard, Products, Sales...)
│   └── Dialogs/          → AddEditProduct, ReceiptPreview
└── Converters/
    └── BoolToVisibilityConverter.cs
```

---

## 🔑 Key Design Decisions

**Offline-first with SQLite**
The client runs the store in an area with unreliable internet. SQLite stores everything in a single local file — no server to maintain, no connection errors.

**Code-Behind over MVVM**
A deliberate tradeoff. Full MVVM would add significant complexity for a single-developer, deadline-driven project. Code-behind keeps things readable and maintainable without sacrificing the Clean Architecture in the layers below.

**Soft Delete for Products**
Products are never permanently deleted — they are marked `IsActive = false`. This preserves the integrity of historical invoice data while hiding discontinued products from active views.

**Dependency Injection throughout**
Every service, repository, and UI component is registered in the DI container at startup (`App.xaml.cs`). This makes dependencies explicit and keeps components loosely coupled.

---

## 📋 How It Works — Core Flow

```
User logs in
    └─► SessionService stores the user + role
            └─► MainWindow shows/hides features based on role
                    └─► Each Page resolves its dependencies from DI
                            └─► Services call Repositories
                                    └─► Repositories talk to SQLite via EF Core
```

---

## 🗄️ Database Schema (simplified)

```
Users          → Id, Username, PasswordHash, Role, IsActive
Products       → Id, Name, Category, Quantity, SellPrice, ReorderLevel, IsActive
SalesInvoice   → Id, InvoiceNumber, Date, UserId, CustomerName, Total, ...
SalesItem      → Id, InvoiceId, ProductId, Quantity, UnitPrice
PurchaseInvoice→ Id, InvoiceNumber, Date, SupplierName, TotalCost
PurchaseItem   → Id, InvoiceId, ProductId, Quantity, UnitCost
```

---

## 📦 Publish (Build for Client)

In Visual Studio: right-click the `WPF` project → **Publish** → Folder, with these settings:

| Setting | Value |
|---|---|
| Configuration | Release |
| Deployment Mode | Self-Contained |
| Target Runtime | win-x64 |
| Produce single file | ✅ |

The output folder contains everything the client needs. Just copy the folder to their machine and run `StoreApp.UI.exe`.

---

## 🙌 Acknowledgements

Built as a real-world client project to practice Clean Architecture, EF Core, and WPF development in .NET 8.