# MikePhones Electronics - Full-Stack E-Commerce Platform

MikePhones Electronics is a modern, responsive full-stack e-commerce system for mobile phones and electronics.

## Business Scope

- Sell mobile phones, laptops, gadgets, and accessories.
- Accept phone repair requests.
- Accept used-phone sell requests from customers.
- Provide an admin dashboard for catalog and request management.

## Tech Stack

- Frontend: Angular (standalone components, SCSS)
- Backend: ASP.NET Core Web API (.NET 10)
- Data Access: EF Core + SQL Server
- Database: Microsoft SQL Server
- Architecture: Clean Architecture (API -> Application -> Infrastructure -> Domain)

## Repository Structure

- `backend/src/MikePhones.API` - Controllers and API host configuration
- `backend/src/MikePhones.Application` - DTOs, interfaces, business services
- `backend/src/MikePhones.Infrastructure` - EF Core DbContext, repository implementations, JWT generator
- `backend/src/MikePhones.Domain` - Core entities and enums
- `backend/database/schema.sql` - SQL schema for required tables
- `frontend` - Angular storefront + admin dashboard UI

## Main Delivered Features

### Customer Features

- Home page with hero section, featured products, repair highlights, promo cards, reviews, and CTA buttons.
- Shop page with category filters, product search, sort (price/popularity), product ratings, and add-to-cart.
- Repairs page with brand/model/service selection and form submission.
- Sell your phone page with full request form and image upload support.
- Shopping cart and checkout with quantity updates, order totals, payment selection, and order submission.
- Contact page and floating WhatsApp action button.

### Admin Features

- Admin login (JWT).
- Dashboard statistics (products, orders, new requests, revenue).
- Product CRUD.
- Category management.
- Order status updates.
- Repair request status updates.
- Sell-phone request status updates.
- Notification center with mark-as-read.

## Required Database Tables Covered

The schema includes:

- `Users`
- `Products`
- `Categories`
- `Orders`
- `OrderItems`
- `Repairs`
- `PhoneSellRequests`
- `ProductImages`
- `Customers`

Additional supportive tables:

- `ProductReviews`
- `AdminNotifications`

## Key API Endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/users`
- `GET/POST/PUT/DELETE /api/products`
- `POST /api/products/{id}/ratings`
- `GET/POST/PUT/DELETE /api/categories`
- `POST /api/orders`
- `GET /api/orders`
- `PATCH /api/orders/{id}/status`
- `POST /api/repairs`
- `GET /api/repairs`
- `PATCH /api/repairs/{id}/status`
- `POST /api/sellphones`
- `GET /api/sellphones`
- `PATCH /api/sellphones/{id}/status`
- `GET /api/dashboard/stats`
- `GET /api/notifications`
- `PATCH /api/notifications/{id}/read`

## Local Run Instructions

## 1) Backend

Quickest way (from repo root):

```powershell
.\run-backend.ps1
```

`run-backend.ps1` automatically stops stale `MikePhones.API` background processes to avoid DLL file-lock errors.

Hot-reload mode:

```powershell
.\run-backend.ps1 -Watch
```

Alternative (no script):

```powershell
dotnet run --project .\backend\src\MikePhones.API\MikePhones.API.csproj
```

Default development URL from launch settings:

- `https://localhost:7054`
- `http://localhost:5029`

## 2) Frontend

```powershell
cd frontend
npm install
npm start
```

Angular dev URL:

- `http://localhost:4300`

## 3) Admin Seed Account

- Email: `admin@mikephones.com`
- Password: `Admin@12345`

## 4) SQL Server

- Development uses LocalDB by default: `(localdb)\\MSSQLLocalDB`.
- Update connection string in `backend/src/MikePhones.API/appsettings.Development.json` or `appsettings.json` if you use SQL Express/full SQL Server.
- Optional: execute `backend/database/schema.sql` directly in SQL Server.

## Docker Setup

Run the full stack (SQL Server + API + Angular web) with Docker Compose.

1. Create a local env file:

```powershell
Copy-Item .env.example .env
```

2. Start containers:

```powershell
docker compose up --build -d
```

3. Open services:

- Frontend: `http://localhost:4300`
- Backend API: `http://localhost:5029`
- SQL Server: `localhost,14333`

4. Stop containers:

```powershell
docker compose down
```

Optional: remove DB volume too (fresh start):

```powershell
docker compose down -v
```

## Notes

- API auto-creates database schema on startup via `EnsureCreated`.
- CORS is configured for Angular localhost origin.
- Theme toggle (dark/light) is available in the navbar.

## Git Workflow (Small, Clean Commits)

Use small commits grouped by area so GitHub diffs stay readable.

1. Check what changed:

```powershell
git status
git diff --name-only
```

2. Commit frontend changes only:

```powershell
git add frontend/
git commit -m "feat(frontend): improve home and repairs UI"
```

3. Commit backend/API changes only:

```powershell
git add backend/
git commit -m "feat(api): update seeding and CORS handling"
```

4. Commit infra/docs separately:

```powershell
git add compose.yaml .dockerignore .env.example README.md run-backend.ps1
git commit -m "chore(devops): add docker and local run improvements"
```

5. Push:

```powershell
git push
```

Recommended commit prefixes:

- `feat:` new feature
- `fix:` bug fix
- `chore:` tooling/config/refactor without feature behavior
- `docs:` documentation only
