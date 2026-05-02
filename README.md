# GovScheme — Government Scheme Eligibility Portal

A desktop application built with **C# WinForms (.NET Framework 4.7.2)** and **PostgreSQL** that helps citizens discover, check eligibility for, and apply to government schemes — while giving admins a full management dashboard.

## Features

### Citizen Portal
- **Scheme Browser** — Search and filter 15+ government schemes with full detail panel
- **Eligibility Checker** — Instant eligibility check based on age, income, gender, caste, state
- **My Applications** — Track application status, view certificates, withdraw applications
- **Deadline Tracker** — Color-coded urgency alerts for approaching deadlines
- **Dashboard** — Profile completion bar, personalized stat cards, deadline alerts

### Admin Portal
- **Overview Dashboard** — 6 stat cards, recent pending apps, activity timeline
- **Scheme Management** — Add/filter schemes with type, category, and status filters
- **Application Review** — Bulk approve/reject with auto-eligibility badges
- **Citizen Directory** — Full citizen list with application history
- **Reports** — Approval rate analytics with CSV export
- **Settings** — Dark mode, about, database backup

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | C# WinForms |
| Backend | .NET Framework 4.7.2 |
| Database | PostgreSQL (via Npgsql) |
| Theming | Custom ThemeManager (Light/Dark mode) |

## Setup

### Prerequisites
- Visual Studio 2019+ with .NET Desktop Development workload
- PostgreSQL 12+

### Database Setup
1. Create a database named `govschemedb` in PostgreSQL
2. Run `database_setup.sql` to create tables and insert mock data

### Run
1. Open `govermentProj.sln` in Visual Studio
2. Restore NuGet packages
3. Build and Run (F5)

### Test Credentials
| Role | Email | Password |
|------|-------|----------|
| Citizen | gargi123@gmail.com | gargi |
| Admin | admin@gov.in | admin123 |

## Database Schema

```
govschemedb
├── users              — Registered users (citizens + admins)
├── schemes            — Government & private schemes (27 columns)
├── applications       — Citizen applications with status tracking
├── activity_log       — Admin audit trail
├── notifications      — Citizen alerts & updates
└── scheme_views       — Scheme interaction tracking
```
