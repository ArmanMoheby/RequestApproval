# RequestApproval

This repository contains the RequestApproval API — a simple request approval service built using an Onion architecture (.NET 9).

---

## Summary (English)
- Architecture: Onion (Domain, Application, Infrastructure, Api).
- Features: JWT authentication, role-based authorization (Employee, Manager, Finance), request creation and approval workflow, soft-delete, seeded users and roles, Serilog, Prometheus metrics.

## خلاصه (فارسی)
- پروژه بر پایهٔ معماری Onion ساخته شده است (Domain، Application، Infrastructure، Api).
- قابلیت‌ها: JWT، احراز هویت براساس نقش، ایجاد و تأیید درخواست، حذف نرم، کاربران و نقش‌های نمونه، Serilog، متریک پرومتئوس.

---

## Project layout
- src/Domain: Entities and domain logic (Request entity, enums).
- src/Application: Use-cases, DTOs, validators, services (RequestService), contracts/interfaces.
- src/Infrastructure: EF Core DbContext, Identity, repositories, UnitOfWork, seeders, migrations.
- src/Api: Minimal API endpoints, middleware, bootstrapping (Program.cs), Swagger.

---

## Seed data
- Roles: Employee, Manager, Finance
- Users (seeded):
  - employee1 / employee1@test.com / Employee@123 (Employee)
  - employee2 / employee2@test.com / Employee@123 (Employee)
  - manager1  / manager1@test.com  / Manager@123  (Manager)
  - finance1  / finance1@test.com  / Finance@123  (Finance)

Seeder behavior: roles are created if missing; users are created only if not present. Seeded users have EmailConfirmed = true.

---

## API Endpoints
- POST /auth/register — register user (returns AuthResponseDto)
- POST /auth/login — login and receive JWT
- POST /requests — create request (Employee role required)
- GET /requests — list requests visible to current user
- POST /requests/{id}/approve — approve request (only allowed role)
- POST /requests/{id}/reject — reject request (only allowed role)

All endpoints return ApiResponse<T> / ApiResponse wrapper types.

---

## Business rules
- Request assigned role is determined by RequestApprovalOptions.ManagerApprovalThreshold: if amount <= threshold => Manager, else Finance.
- Only pending requests can be approved or rejected.
- Get requests returns requests created by current user OR requests assigned to the role(s) of the current user.

---

## Running locally
1. Ensure .NET 9 SDK is installed.
2. Configure ConnectionString and Jwt settings in src/Api/appsettings.json or environment variables.
3. Apply migrations:
   dotnet ef database update --project src/Infrastructure --startup-project src/Api
4. Run API:
   dotnet run --project src/Api
5. Open Swagger: https://localhost:<port>/swagger

The application runs IdentitySeeder at startup to ensure roles and sample users exist.

---

## Observability & security notes
- Serilog configured via appsettings.
- HTTP logging enabled with body limits.
- Prometheus metrics exposed.
- Use a secure Jwt.SecretKey in production and protect Swagger.

---

If you want, I can also add a PowerShell script to run migrations and start the API, or generate a Postman collection for these endpoints.
