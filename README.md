# 🏛 Banking Management System

A full-stack banking management system built with **ASP.NET Core 8** and **React.js**, featuring role-based access control, loan management with EMI processing, fraud detection, audit logging, and cloud-ready deployment.

---

## 🖼 Screenshots

| Login Page | Dashboard | Loan Management |
|---|---|---|
| Role-based login (Admin / Employee) | Real-time overview with recent activity | 4 loan types with EMI calculator |

<img width="1890" height="866" alt="Login Page" src="https://github.com/user-attachments/assets/527b4998-a5df-486c-8ade-f315d971fc45" />
<img width="1910" height="2236" alt="DashBoard" src="https://github.com/user-attachments/assets/2a79d4e2-489b-47be-8048-91c500ee8005" />
<img width="1897" height="867" alt="Loan " src="https://github.com/user-attachments/assets/6aee0350-8484-4ee5-86f9-a4974e787bd8" />


---

## 🚀 Tech Stack

| Layer | Technology |
|---|---|
| **Frontend** | React.js, Axios, React Router DOM |
| **Backend** | C# ASP.NET Core 8 Web API |
| **Database** | SQL Server + Entity Framework Core 8 |
| **Authentication** | JWT (JSON Web Tokens) + BCrypt password hashing |
| **Deployment** | Azure App Service / AWS Elastic Beanstalk |

---

## ✅ Features

### 🔐 Security & Authentication
- JWT-based authentication with 7-day token expiry
- BCrypt password hashing for secure storage
- Role-Based Access Control (Admin / Employee)
- Audit logging — tracks every action with user, role, timestamp

### 👤 Customer Management
- Auto-generated sequential CR numbers (CR10000001, CR10000002...)
- Customer registration with email, phone, status
- Search by name, phone, or CR number
- Per-customer PDF report generation

### 🏦 Account Management
- Multiple account types: Savings, Checking, Current, Credit Card
- Live balance tracking — updates after every transaction and EMI payment
- Account linked to customer via CR number

### 💳 Loan Management
- **4 loan types** with individual interest rates:
  - 👤 Personal Loan — 14.5% p.a.
  - 🏠 Home Loan — 8.5% p.a.
  - 🚗 Vehicle Loan — 10.5% p.a.
  - 💼 Business Loan — 12.0% p.a.
- Live EMI calculator (principal + interest + monthly payment)
- Loan approval workflow (Admin only)
- EMI payment with automatic account balance deduction
- Progress tracking and EMI history

### ⇄ Transaction Engine
- Deposit, Withdrawal, Transfer
- Transaction recorded against CR number
- 10-day recent transaction view on dashboard

### 📊 Reports & Export
- PDF reports for individual customers (accounts + loans + transactions)
- Bulk PDF print for Customers, Accounts, Loans, Transactions
- CSV export with filters (date range, type, status) — Admin only

### 🚨 Fraud Detection (Admin only)
- Large transaction alerts (≥ LKR 100,000)
- Suspicious activity detection (multiple large withdrawals in one day)
- Delinquent loan detection (no EMI in 35+ days)

### 📋 Audit Logging (Admin only)
- Tracks: action, entity, entity ID, performed by, role, timestamp

---

## 🏗 Project Structure

```
BankingAPI/                     ← ASP.NET Core 8 Web API
├── Controllers/
│   ├── AuthController.cs       ← Login, staff creation
│   ├── CustomerController.cs   ← CRUD + CR number generation
│   ├── AccountController.cs    ← Account management
│   ├── TransactionController.cs← Deposit, Withdrawal, Transfer
│   ├── LoanController.cs       ← Loan apply, approve, EMI payment
│   ├── AuditController.cs      ← Audit log viewer (Admin)
│   └── FraudController.cs      ← Fraud detection (Admin)
├── Models/
│   ├── User.cs
│   ├── Customer.cs             ← CustomerNo (CR number)
│   ├── Account.cs
│   ├── Transaction.cs
│   ├── Loan.cs                 ← LoanType, InterestRate, TotalPayable
│   ├── EmiPayment.cs
│   └── AuditLog.cs
├── DTOs/                       ← Data Transfer Objects
├── Data/
│   └── BankingContext.cs       ← EF Core DbContext
├── Helpers/
│   └── LoanTypeConfig.cs       ← Interest rate calculations
└── Services/
    └── AuditService.cs

banking-frontend/               ← React.js
├── src/
│   ├── pages/
│   │   ├── Login.jsx           ← Role-based login page
│   │   └── Dashboard.jsx       ← Full banking dashboard
│   └── App.js                  ← Route setup
```

---

## ⚙️ Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (Developer Edition — free)
- [Node.js 18+](https://nodejs.org)
- [Visual Studio 2022](https://visualstudio.microsoft.com)

### 1 — Clone the repository

```bash
git clone https://github.com/EdwinLoys/Banking-Management-System.git
cd Banking-Management-System
```

### 2 — Configure the backend

Do not commit database passwords or JWT signing keys. For local development, configure the connection string and JWT key using .NET User Secrets or environment variables. For Docker, use the repository-root `.env` file (created from `.env.example`) and keep it out of Git.

Example local environment variable names:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=BankingDB;User Id=sa;Password=YOUR_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
$env:Jwt__Key = "YOUR_RANDOM_JWT_SECRET_OF_AT_LEAST_32_BYTES"
```

### 3 — Check and apply the existing database migrations

This repository already contains Entity Framework Core migrations. Do **not** create another `InitialCreate` migration for an existing database.

First, inspect the migration history and compare it with the target database:

```powershell
dotnet ef migrations list --project BankingAPI/BankingAPI.csproj
```

For a brand-new, empty development database only, after configuring the correct connection string and taking a backup where applicable, apply the repository's existing migrations:

```powershell
dotnet ef database update --project BankingAPI/BankingAPI.csproj
```

For an existing database containing banking data, do not run migrations until you have verified its `__EFMigrationsHistory` rows against the migration list and taken a restorable backup. Never use `docker compose down -v` to troubleshoot a database.

### 4 — Create the first Admin account

To create it automatically on API startup, configure `BootstrapAdmin__Email` and `BootstrapAdmin__Password` as server-side environment variables (or .NET user secrets) before starting the API. The password must be 12–72 UTF-8 bytes; `BootstrapAdmin__FullName` is optional. After the account is created, remove the bootstrap secrets. They are only used when the migrated database contains no users, and never reset an existing account.

Alternatively, leave both variables unset, start the API (press **F5**), and call this in Swagger (`https://localhost:7001/swagger`):

```
POST /api/auth/create-staff
```
```json
{
  "fullName": "Your Name",
  "email":    "your-admin@example.com",
  "password": "ChooseYourOwnUniqueStrongPassword",
  "role":     "Admin"
}
```

### 5 — Start the React frontend

```bash
cd banking-frontend
npm install
npm start
```

Open [http://localhost:3000](http://localhost:3000)

---

## 🔑 Initial administrator account

There are no default login credentials. On a new, migrated database, configure `BootstrapAdmin__Email` and `BootstrapAdmin__Password` on the API host to create the initial Admin on startup, or use `POST /api/auth/create-staff` to create the first account manually. The login uses the configured email and password. After that, only an authenticated administrator can create staff accounts. Never put these credentials in frontend/Vercel `REACT_APP_*` variables.

---

## ☁️ Deploy the React frontend to Vercel

The React frontend can be deployed to Vercel. The ASP.NET Core API and SQL Server database are separate services and must be hosted on a backend-capable platform; Vercel does not run this repository's Docker Compose SQL Server/API stack as-is.

### Vercel project settings

1. Import this GitHub repository into Vercel.
2. Set the **Root Directory** to `banking-frontend`.
3. Use the Create React App framework preset.
4. Use `npm run build` as the build command and `build` as the output directory. The included `vercel.json` supplies these settings and the SPA route fallback.
5. Add the following environment variable for **Production**, **Preview**, and **Development** as appropriate:

   - `REACT_APP_API_URL`: the HTTPS base URL of the separately deployed ASP.NET Core API (no trailing slash).

6. Configure the API's CORS allowed origin to the exact Vercel frontend domain, for example `https://your-project.vercel.app`.
7. Deploy the project and test login, customer lookup, account operations, transactions, and loans against the deployed API.

Do not set `REACT_APP_API_URL` to `http://localhost:10000` for a public deployment. The React build embeds this value at build time, so trigger a new deployment after changing it. Never place SQL passwords, JWT signing keys, or other backend secrets in Vercel's `REACT_APP_*` variables because those values are exposed to browser users.

### Backend hosting requirement

Deploy the .NET 8 API and SQL Server database separately (for example, to Azure or another platform that supports containers and persistent SQL Server storage). Configure the API's database connection string, JWT key, and CORS origin as server-side environment variables. Do not expose the database directly to the public internet.

---

## 🌐 API Endpoints

### Auth
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/login` | Login — returns JWT token |
| POST | `/api/auth/create-staff` | Create Admin or Employee account |

### Customer
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/customer` | Get all customers (with search/filter) |
| GET | `/api/customer/recent` | Customers created in last 10 days |
| GET | `/api/customer/{id}` | Get customer by ID (for PDF) |
| GET | `/api/customer/by-crno/{crNo}` | Get customer by CR number |
| POST | `/api/customer` | Create customer (auto CR number) |
| PUT | `/api/customer/{id}` | Update customer |
| DELETE | `/api/customer/{id}` | Delete customer (Admin only) |
| GET | `/api/customer/export/csv` | Export customers to CSV |

### Account
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/account` | Get all accounts |
| GET | `/api/account/recent` | Accounts created in last 10 days |
| GET | `/api/account/summary` | Balance summary by account type |
| POST | `/api/account/create` | Create account linked to CR number |

### Transaction
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/transaction` | Get all transactions |
| POST | `/api/transaction/deposit` | Deposit to account |
| POST | `/api/transaction/withdraw` | Withdraw from account |
| POST | `/api/transaction/transfer` | Transfer between accounts |
| GET | `/api/transaction/export/csv` | Export transactions to CSV |

### Loan
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/loan` | Get all loans |
| GET | `/api/loan/types` | Get loan types and rates |
| POST | `/api/loan/apply` | Apply for loan (auto LN number) |
| PUT | `/api/loan/{id}/approve` | Approve loan (Admin only) |
| PUT | `/api/loan/{id}/reject` | Reject loan (Admin only) |
| POST | `/api/loan/pay-emi` | Pay EMI installment |
| GET | `/api/loan/export/csv` | Export loans to CSV |

### Admin Only
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/audit` | View audit log |
| GET | `/api/fraud/large-transactions` | Large transaction alerts |
| GET | `/api/fraud/suspicious-activity` | Suspicious activity alerts |
| GET | `/api/fraud/delinquent-loans` | Overdue EMI loans |

---

## 🐳 Docker (Full Stack)

Docker support is available for the ASP.NET Core API, React frontend, and a local SQL Server 2022 Developer database.

### Requirements

- Docker Desktop with Docker Compose v2
- At least 4 GB RAM available to Docker for the SQL Server container

### Start the application locally

1. Copy `.env.example` to `.env` in the repository root.
2. Replace `SA_PASSWORD` and `JWT_KEY` with your own strong secret values, and optionally set the bootstrap admin values. Do not commit the `.env` file.
3. Start SQL Server first:

```bash
docker compose up -d database
```

4. Apply the existing EF Core migrations to the SQL Server database. With the .NET 8 SDK installed, run:

```bash
cd BankingAPI
dotnet ef database update
```

In PowerShell, load the same values from your `.env` file (replace the example values below with the values you chose), then run the migration command from the API project folder:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=BankingDB;User Id=sa;Password=YOUR_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
$env:Jwt__Key = "YOUR_RANDOM_JWT_SECRET_OF_AT_LEAST_32_BYTES"
dotnet ef database update
```

The SQL Server container must be healthy first. If the EF command is not installed, install the .NET 8 tool with `dotnet tool install --global dotnet-ef --version 8.0.0`.

5. Start the API and frontend after migrations have completed:

```bash
docker compose up --build -d
```

Open the frontend at [http://localhost:8080](http://localhost:8080). The API health endpoint is [http://localhost:10000/health](http://localhost:10000/health).

Useful commands:

```bash
docker compose ps
docker compose logs -f api
docker compose logs -f frontend
docker compose down
```

To stop containers and preserve database data, use `docker compose down`. To delete the database volume as well, use `docker compose down -v` (this permanently deletes local database data).

### Environment variables for deployment

Configure these values in your hosting platform rather than committing secrets:

- `ConnectionStrings__DefaultConnection`: SQL Server connection string.
- `Jwt__Key`: random secret of at least 32 bytes.
- `Cors__AllowedOrigins__0`: exact public frontend origin, including scheme.
- `ASPNETCORE_HTTP_PORTS`: API container listens on port 10000.
- `BootstrapAdmin__Email` and `BootstrapAdmin__Password`: optional initial admin credentials, configured only on the API host and removed after the first account is created.
- `BootstrapAdmin__FullName`: optional display name for the initial administrator.
- `REACT_APP_API_URL`: public API base URL, supplied when building the React image.

The React application embeds its API URL at build time. Rebuild the frontend image after changing `REACT_APP_API_URL`. The API Swagger UI is disabled by default in Production. For local Docker development, set `SWAGGER_ENABLED=true` in `.env` and recreate the API container. Keep it `false` on public deployments. The `/health` endpoint is available in all environments.

GitHub Actions builds both Docker images on pushes and pull requests to `master`. These image builds do not replace runtime checks, database migration checks, or business-logic tests.

---

## ☁️ Deployment

### Azure
- **API** → Azure App Service (Windows, .NET 8)
- **Frontend** → Azure Static Web Apps
- **Database** → Azure SQL Database

### AWS
- **API** → AWS Elastic Beanstalk (.NET 8)
- **Frontend** → S3 + CloudFront
- **Database** → Amazon RDS (SQL Server)

---

## 📄 License

This project is built for learning and portfolio purposes.

---

## 👤 Author

**Edwin Loys**
- GitHub: (https://github.com/EdwinLoys)
- LinkedIn: (http://www.linkedin.com/in/clingtonloys)
