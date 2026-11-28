# Orion SSD Destek Merkezi — After-Sales Support & Quality Control Platform

A web platform for a manufacturer's **after-sales support (SSD)** and **incoming quality control (GKK)** teams:
customer complaints, field service, technician forms, returns and reporting in one place.

> 🇹🇷 Satış sonrası destek ve giriş kalite kontrol departmanı için geliştirilmiş web uygulaması. Müşteri bildirimleri,
> servis yönlendirme, teknisyen hizmet formu (imzalı), iade ve raporlama tek ekrandan yönetilir.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4) ![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Web%20API-512BD4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-Dapper-CC2927) ![Tests](https://img.shields.io/badge/tests-64%20passing-2EA44F)

<!-- Screenshots: panel, complaint detail, technician form on mobile -->

## Background

The project started in **2023** as an incoming quality control (GKK) tool. The same department also runs after-sales
support, so after listening to the team's day-to-day problems it was extended into a full after-sales platform.
That history is why the code base still has `Gkk` names next to the `Ssd` modules.

Company names, data and images have been removed. **Orion** is a placeholder brand, and every record in the demo is fictional.

## Features

**After-sales support (SSD)**
- Complaint intake with customer, product, warranty, reason and source (call center, web form, dealer, field team…)
- Status flow: *New → In action → Resolved*, with a full status history for every complaint
- Actions: send a **service technician** or **ship a part/product**, including multi-step cases
- **Technician portal** (mobile friendly): assigned jobs, service form with customer and technician **signatures**,
  paid/out-of-warranty service amounts
- Customer satisfaction survey and closing with diagnosis
- Returns, customers, products, service companies and staff management
- Dashboard: status breakdown, monthly trend, most problematic products, latest activity
- **Report designer**: choose columns, export to Excel

**Quality control (GKK)**
- Control definitions and control forms, inspection records with photos
- Work orders and stock movements

**Platform**
- Role-based access: Admin, User, Viewer (read-only) and Technician
- Web Push notifications
- UI in Turkish, English, Russian and Arabic
- Demo mode: a separate database, sample data that can be reset, and blocked destructive actions

## Architecture

```
Browser ──► Orion_GKK_UI (ASP.NET Core MVC, cookie auth, roles)
                 │  HTTP + API key
                 ▼
            Orion_GKK_Api_Service (ASP.NET Core Web API, Swagger)
                 │  Dapper
                 ▼
            SQL Server
```

| Project | Purpose |
|---|---|
| `Orion_GKK_Api_Service` | REST API: controllers, Dapper repositories, API-key middleware, password hashing, Web Push |
| `Orion_GKK_UI` | MVC front end: Razor views, localization (resx), Excel export with ClosedXML |
| `Orion_GKK_Api_Service.Tests` | xUnit tests: API key, demo-mode guards, file upload validation, password hashing |
| `demo/` | Demo database scripts, data seeder (`Orion.DemoSeed`) and `Demo.ps1` helper |
| `db/` | SQL scripts for tables and views added to the base schema |

**Tech stack:** C#, .NET 8, ASP.NET Core MVC & Web API, Dapper, Microsoft SQL Server, Bootstrap, jQuery, Chart.js,
ClosedXML, WebPush, Swagger, xUnit.

## Running locally

Requirements: .NET 8 SDK, SQL Server (Express is enough, using Windows authentication).

```powershell
# 1. Create the demo database, schema and reference data
powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 kur

# 2. Build and start the API (port 5219) and the UI (port 5300)
powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 derle
powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 baslat -Hazirlik

# 3. Load the sample data, then restart in demo mode
powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 hazirla
powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 baslat
```

Open http://localhost:5300. Use `Demo.ps1 sifirla` to reset everything to the initial state.

Secrets are never stored in the repository. Connection strings, API keys and demo passwords are read from
environment variables or local files that are git-ignored (`appsettings.Development.json`, `demo/.yerel/`).

## Tests

```powershell
dotnet test Orion_GKK_Api_Service.Tests
```

## Credits

The admin UI is based on the free [Dashmin](https://htmlcodex.com) Bootstrap template by HTML Codex.
