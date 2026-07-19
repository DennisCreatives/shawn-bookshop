# Shawn Bookshop — Management & POS System

A complete ASP.NET Core 8 MVC application for running a real bookshop: catalogue management,
customers, point-of-sale (POS) checkout, and printable receipts branded with the Shawn Bookshop logo.

## Modules included
- **Dashboard** — today's sales, monthly revenue, low-stock alerts, recent transactions
- **Books** — full CRUD, search, filter by category, low-stock highlighting
- **Categories** — full CRUD
- **Authors** — full CRUD
- **Customers** — full CRUD + purchase history
- **Point of Sale (POS)** — add books to a cart, apply discount, choose payment method, auto 16% VAT,
  auto stock deduction, and instant printable receipt
- **Sales History** — filter by date range, view/print any past receipt
- **User accounts** — Login/Register/Logout via ASP.NET Core Identity (roles: Admin, Cashier)

## How to open in Visual Studio
1. Install **Visual Studio 2022** (17.8+) with the **ASP.NET and web development** workload,
   and the **.NET 8 SDK**.
2. Extract this zip, then double-click `ShawnBookshop.sln`.
3. Visual Studio will automatically restore the NuGet packages the first time you build
   (requires internet access to nuget.org). If it doesn't restore automatically, right-click
   the solution in Solution Explorer → **Restore NuGet Packages**.
4. Press **F5** (or Ctrl+F5) to run. The app creates and seeds a local SQLite database
   (`ShawnBookshop.db`) automatically on first run — no manual database setup needed.

## Default login
- **Email:** admin@shawnbookshop.co.ke
- **Password:** Admin@123

(Change this password immediately after your first login in a real deployment.)

## Editing the shop's details on the receipt
Open `appsettings.json` and edit the `ShopInfo` section — shop name, address, phone,
email, tax PIN, and logo path all flow through to the receipt and navigation bar automatically.

## Logo
A unique vector logo (`wwwroot/images/logo.svg`) was designed for Shawn Bookshop — a navy and
gold emblem featuring an open book and a rising quill/spark, with the shop name and tagline
curved around the rim. It's used in the navbar, browser tab icon, and on every printed receipt.
Swap the file (keep the same name, or update `LogoPath` in `appsettings.json`) to use your own artwork.

## Notes on VAT
The POS applies Kenya's standard 16% VAT automatically to (subtotal − discount). Adjust the
rate in `SalesController.Checkout()` if your business needs a different rate or tax-exempt items.

## Project structure
```
ShawnBookshop.sln
ShawnBookshop/
  Controllers/      MVC controllers for every module
  Models/            Book, Author, Category, Customer, Sale, SaleItem, ShopSettings
  Data/              AppDbContext (EF Core + Identity), SeedData, session helpers
  Views/             Razor views (Bootstrap 5 UI)
  wwwroot/            CSS + the SVG logo
  Program.cs          App startup / DI / middleware pipeline
  appsettings.json    Connection string + shop branding info
```
