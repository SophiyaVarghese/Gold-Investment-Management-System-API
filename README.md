
# Gold Investment Management System API

![ASP.NET Core 10](https://img.shields.io/badge/ASP.NET_Core_10-Web_API-blue)
![C#](https://img.shields.io/badge/C%23-.NET-purple)
![Entity Framework Core 9](https://img.shields.io/badge/EF_Core_9-Code_First-green)
![SQL Server](https://img.shields.io/badge/SQL_Server-Express-red)
![JWT](https://img.shields.io/badge/JWT-Authentication-orange)

A secure, role-based RESTful Web API built using **ASP.NET Core 10**, **Entity Framework Core 9**, and **SQL Server** for managing a **Gold Rate Lock-In Investment Scheme**.

This project simulates a real-world gold investment business where customers lock today's gold rate, purchase gold, earn maturity benefits, while Business Development Officers (BDOs) and Business Development Managers (BDMs) automatically receive commissions and performance bonuses.

---

# Project Highlights

- ASP.NET Core Web API
- Entity Framework Core (Code First)
- SQL Server Express
- JWT Authentication
- ASP.NET Core Identity
- Role-Based Authorization
- OTP Password Reset
- Gmail Email Notifications
- Commission Engine
- Wallet Ledger
- Gold Maturity Tracking
- Dashboard Reporting
- Database Transactions
- Swagger Documentation

---

# Business Workflow

```text
Admin
 │
 ├──► Creates BDM
 │         │
 │         └──► Creates BDO
 │                   │
 │                   └──► Creates Customer
 │
 └──► Sets Today's Gold Rate
                     │
                     ▼
              Customer Purchases Gold
                     │
                     ▼
             Purchase Created
              │              │
              ▼              ▼
       BDO Commission   BDM Commission
              │              │
              └──────┬───────┘
                     ▼
              Wallet Updated
                     │
                     ▼
          Investment Matures
             │           │
             ▼           ▼
         Claim Gold   Reinvest
```

---

# Technology Stack

| Category | Technology |
|----------|------------|
| Backend | ASP.NET Core 10 Web API |
| Language | C# |
| ORM | Entity Framework Core 9 |
| Database | SQL Server Express |
| Authentication | JWT Bearer Authentication |
| Identity | ASP.NET Core Identity |
| Email | MailKit (Gmail SMTP) |
| Documentation | Swagger / OpenAPI |
| Dependency Injection | Built-in DI |
| Mapping | Manual DTO Mapping |

---

# Features

## Authentication & Security

- JWT Login
- Change Password
- Forgot Password
- OTP Verification
- Password Reset
- Account Lockout
- Security Alert Emails
- Role-Based Authorization
- Role-Based Data Access

---

## User Management

Supports four user roles:

- Admin
- Business Development Manager (BDM)
- Business Development Officer (BDO)
- Customer

Admin can

- Create Users
- Activate Users
- Deactivate Users

---

## Gold Investment

- Lock Today's Gold Rate
- Purchase Gold
- Automatic Maturity Tracking
- Claim Gold
- Reinvestment

---

## Wallet

- Wallet Balance
- Credit Transactions
- Debit Transactions
- Transaction History
- Withdrawal Validation

---

## Commission Engine

Automatically calculates

- 7% BDO Commission
- 2% BDM Commission

Database transactions ensure Purchase, Commission and Wallet updates succeed together or rollback together.

---

## Performance Bonus

Automatically awards BDM performance bonus when monthly team business crosses the configured target.

Features include

- Monthly Business Calculation
- Automatic Bonus Credit
- Wallet Update
- Bonus History

---

## Dashboard

Separate dashboards for

- Admin
- Customer
- BDO
- BDM

Includes

- Gain/Loss Calculation
- Today's Gold Value
- Date Range Reports
- Pagination
- Role-Based Filtering

---

## Email Notifications

Email notifications are sent for

- OTP Verification
- Password Reset
- Account Lockout
- Edit Request Submission
- Edit Request Approval
- Edit Request Rejection

---

## Business Rules

- Gold purchases allowed only between **8:00 AM – 12:00 AM IST**
- OTP expires after **5 minutes**
- OTP can only be used once
- Account locks after **5 failed login attempts**
- Investment matures after **330 days**
- Wallet balance validation before debit

---

# API Modules

| Controller | Responsibility |
|------------|----------------|
| AuthController | Login, Change Password |
| UserController | User Management |
| ForgotPasswordController | OTP & Password Reset |
| GoldRateController | Gold Rate Management |
| PurchaseController | Purchase, Claim Gold, Reinvest |
| WalletController | Wallet Management |
| DashboardController | Reports & Dashboards |
| EditRequestController | Profile Update Workflow |

---

# Database Design

## Identity Tables

- Users (Customized ASP.NET Identity User)
- AspNetRoles
- AspNetUserRoles
- AspNetUserClaims
- AspNetUserLogins
- AspNetUserTokens
- AspNetRoleClaims

## Custom Tables

- GoldRates
- Purchases
- WalletTransactions
- Commissions
- PerformanceBonuses
- EditRequests
- OtpVerifications

---

# Entity Relationship Overview

```text
 Users
>  │
>  ├──► Purchases ─────────► Commissions
>  │        ▲
>  │        │
>  │   GoldRates
>  │
>  ├──► WalletTransactions
>  ├──► EditRequests
>  ├──► OtpVerifications
>  └──► PerformanceBonuses
>
> Commissions
>      │
>      └──► EarnerUserId → Users

---

# Project Statistics

| Item | Count |
|------|------:|
| Controllers | 8 |
| REST API Endpoints | 30+ |
| Database Tables | 14 |
| Identity Tables | 7 |
| Custom Tables | 7 |
| DTOs | 20+ |
| Custom Models | 7 |
| Roles | 4 |
| Shared Services | 1 |

---

# Folder Structure

```text
GoldRateLockIn
│
├── README.md
├── .gitignore
├── GoldRateLockIn.slnx
│
└── GoldRateAPI
    ├── Controllers
    ├── Data
    ├── Docs
    │   └── Images
    ├── DTOs
    ├── Interfaces
    ├── Migrations
    ├── Models
    ├── Services
    ├── Properties
    ├── Program.cs
    ├── appsettings.Example.json
    └── GoldRateAPI.csproj
```

---

# Screenshots

## Swagger

![Swagger](GoldRateAPI/Docs/Images/swagger-home.PNG)

---

## Login

![Login](GoldRateAPI/Docs/Images/login-api.PNG)

---

## Account Lockout

![Lockout](GoldRateAPI/Docs/Images/login-lock.PNG)

---

## Purchase API

![Purchase](GoldRateAPI/Docs/Images/purchase-api.PNG)

---

## Wallet

![Wallet](GoldRateAPI/Docs/Images/wallet-api.PNG)

---

## Wallet Transactions

![Transactions](GoldRateAPI/Docs/Images/wallet-transactions-api.PNG)

---

## Gold Rate

![Gold Rate](GoldRateAPI/Docs/Images/gold-rate-api.PNG)

---

## BDM Dashboard

![Dashboard](GoldRateAPI/Docs/Images/bdm-dashboard-api.PNG)

---

# Running the Project

## Prerequisites

> - .NET 10 SDK
> - Visual Studio 2022 or later (or Visual Studio Code)
> - SQL Server Express
> - Gmail Account with App Password

> ### Setup
> 1. Clone the repository
> 2. Copy `appsettings.Example.json` to `appsettings.json`
> 3. Configure SQL connection string, JWT secret, Gmail SMTP email and App Password.
> 4. **Note:** Migrations are already included. Run `Update-Database` (PMC) or `dotnet ef database update`.
> 5. Run `dotnet run`
> 6. Open `http://localhost:5057/swagger`

 ### Default Admin Credentials
>
> Email: admin@goldrate.com
>
> Password: Admin@123
>
> **Security Note:** Sensitive configuration values are intentionally excluded from source control. Configure them locally in `appsettings.json`.

---

# Future Enhancements

- Angular Frontend
- Refresh Token Authentication
- Docker Support
- Unit Testing
- Serilog Logging
- AutoMapper
- Repository Pattern
- Redis Caching
- GitHub Actions CI/CD

---

# About This Project

This project was developed as a personal learning initiative to gain hands-on experience in modern ASP.NET Core backend development by implementing secure authentication, real-world business logic, financial transactions, role-based authorization, and RESTful API design.

---

# Author

**Sophiya Varghese**

.NET Developer

**LinkedIn**

https://www.linkedin.com/in/sophiya-varghese-54166219a

**GitHub**

https://github.com/SophiyaVarghese

