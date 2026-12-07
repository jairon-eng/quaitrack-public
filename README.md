# QuaiTrack
![Live](https://img.shields.io/badge/demo-live-16a34a?style=flat-square)
![React](https://img.shields.io/badge/React-18-61dafb?style=flat-square&logo=react&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-5-3178c6?style=flat-square&logo=typescript&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8-512bd4?style=flat-square&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?style=flat-square&logo=postgresql&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-realtime-16a34a?style=flat-square)
![Vercel](https://img.shields.io/badge/Vercel-deployed-000000?style=flat-square&logo=vercel&logoColor=white)

**Real-time dock & warehouse coordination system**

> Replaces radio calls and paper logs with a live web dashboard — coordinators assign dock doors, drivers get instant updates, managers track throughput in real time.

## Screenshots

![Login](./docs/login.png)
![Coordinator Dashboard](./docs/coord-dash.png)
![Door Edit Panel](./docs/coord-edit.png)
![Driver Mobile View](./docs/driver.png)

🔗 **Live demo:** https://quaitrack.vercel.app

| Role | Username | Password | Device |
|---|---|---|---|
| Admin | admin | demo123 | Desktop |
| Coordinator | coord | demo123 | Desktop |
| Driver | driver | demo123 | Mobile / PWA |

---

## The Problem

In busy warehouses, dock coordination still relies on radio calls, whiteboards, and paper logs. This creates:

- Constant back-and-forth radio calls between coordinators and drivers
- No real-time visibility into which dock doors are available
- Manual, error-prone shift reports that take time to compile
- Drivers waiting at the wrong door with no way to get updates

## The Solution

QuaiTrack gives every role a live view of dock activity. Changes propagate instantly via WebSockets — no refresh needed. Coordinators manage the dock grid from a desktop, drivers check their assignments on mobile, and admins get shift reports with one click.

---

## Features

- **Live dock grid** — 20 dock doors with real-time status (available, occupied, blocked)
- **Role-based interfaces** — separate views for coordinators, drivers, and admins
- **Real-time updates** — SignalR pushes changes to role-based groups instantly; no blind broadcast
- **Shift reports** — PDF and Excel export of dock activity per shift
- **PWA** — installable on mobile, works offline for read-only views (IndexedDB + auto-sync)
- **i18n** — French, English, Spanish
- **Security** — JWT + refresh tokens with rotation, rate limiting (5 attempts/min on login), HTTP security headers, CORS restricted to known domains, SQL injection blocked via EF Core parameterized queries

---

## Stack

| Layer | Technology |
|---|---|
| Frontend | React 18 + Vite + TypeScript + Tailwind CSS |
| Backend | ASP.NET Core 8 (C#) |
| Database | PostgreSQL 16 |
| Real-time | SignalR (WebSockets, role-based groups) |
| Auth | JWT 8h + Refresh tokens 7d with auto-rotation |
| Deploy | Vercel + Render + Supabase |

---

## Architecture

```
quaitrack/
├── frontend/                  # React + Vite SPA
│   └── src/
│       ├── components/        # Reusable UI components
│       ├── hooks/             # Custom React hooks
│       ├── pages/             # Route-level components
│       ├── services/          # API + SignalR clients
│       └── types/             # TypeScript interfaces
└── backend/QuaiTrack.Api/     # ASP.NET Core REST API
    ├── Controllers/           # HTTP endpoints
    ├── Hubs/                  # SignalR real-time hub
    ├── Models/                # Domain entities
    ├── DTOs/                  # Data transfer objects
    ├── Services/              # Business logic
    └── Data/                  # EF Core + Repository + Unit of Work
```

---

## Design Decisions

- **SignalR with role-based groups** — coordinators, drivers, and admins each receive only the events relevant to them; no blind broadcast
- **Repository + Unit of Work pattern** — keeps the data layer testable and decoupled from business logic
- **JWT with refresh token rotation** — short-lived access tokens (8h) with automatic rotation on refresh; revocation-ready
- **Frontend/backend/DB fully decoupled** — migrating to a different cloud provider requires only environment variable changes, no rewrite
- **Supabase Session Pooler** — avoids IPv6 connection issues on Render's free tier

---

## Run Locally

**Requirements:** Node 20+, .NET 8 SDK, Docker Desktop

```bash
# 1. Database
cd docker && docker-compose up -d

# 2. Backend
cd backend/QuaiTrack.Api
cp appsettings.Development.json.example appsettings.Development.json   # puis remplacer la clé JWT
dotnet restore
dotnet ef database update
dotnet run                    # → http://localhost:5000

# 3. Frontend
cd frontend
cp .env.example .env.local
npm install
npm run dev                   # → http://localhost:5173
```

---

## Security

- Secrets (database connection, JWT key) are never committed: they live in environment variables on Render and in local files ignored by Git (`*.example` templates provided).
- JWT access tokens + refresh tokens, BCrypt password hashing, role-based authorization.

## Author

Contact: [Jairon Misael Herrera Monterroso](https://www.linkedin.com/in/jherreram)