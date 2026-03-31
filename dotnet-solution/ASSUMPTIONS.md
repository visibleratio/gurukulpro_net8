# Migration Assumptions & Gaps

This document records assumptions made during the migration from React/Supabase to .NET 8, and known gaps.

---

## Architecture Assumptions

### 1. Authentication Model
**Original:** Supabase Auth manages JWTs, session refresh, email confirmation, password reset.  
**Assumption:** A custom JWT implementation is used. `Profile` entities store hashed passwords (BCrypt). The `SchoolId` from the profile is embedded in the JWT claim so that every service can filter data by tenant without extra DB calls.  
**Gap:** Email confirmation and password reset flows are not yet implemented. These can be added using `IEmailSender` + ASP.NET Core Data Protection tokens.

### 2. Multi-Tenancy (Row Level Security)
**Original:** Supabase Row Level Security (RLS) policies ensure each school only sees its own data. This is enforced at the database level.  
**Assumption:** In the .NET version, every service method filters by `SchoolId` extracted from the authenticated user's JWT claims. This provides equivalent isolation at the application layer.  
**Gap:** Database-level RLS is not replicated. Consider adding query filters in EF Core (`HasQueryFilter`) for production deployments to add defense-in-depth.

### 3. Storage / File Uploads
**Original:** Supabase Storage (S3-compatible) for student photos and documents.  
**Assumption:** Files are saved to `wwwroot/uploads/` in the API project. The API returns a URL pointing to the static file.  
**Gap:** For production, replace with Azure Blob Storage or AWS S3. Inject `IFileStorageService` and swap implementations.

### 4. Real-Time Features
**Original:** Supabase Realtime provides live updates (e.g., bus tracking refreshes every 60s).  
**Assumption:** Real-time is not implemented in the initial migration. The Blazor client polls the API periodically.  
**Gap:** Add SignalR hubs for real-time notifications and live transport tracking.

### 5. Database
**Original:** PostgreSQL hosted by Supabase.  
**Assumption:** SQLite is used as the default for zero-config local development. EF Core providers are swappable, so switching to SQL Server or PostgreSQL requires only a package swap + connection string change.  
**Gap:** PostgreSQL-specific types (`text[]` for arrays, `jsonb`) are mapped to strings in EF Core. The `DeliveryChannels` on `Notice` and `Participants` on `AgendaEvent` are stored as JSON-serialized strings.

---

## Feature Gaps

| Feature | Status | Notes |
|---|---|---|
| Student photo upload | Partial | API accepts `IFormFile`; Blazor UI uses `InputFile` component |
| Document upload | Partial | Endpoint exists; storage is local filesystem |
| Staff account creation (Edge Fn) | Implemented | `POST /api/auth/create-staff-account` replaces Supabase Edge Function |
| Dashboard KPI stats | Implemented | Computed via DB queries in `DashboardService` |
| Transport map (Leaflet) | Not implemented | Blazor WASM can use Leaflet via JS interop — not included in initial migration |
| Real-time bus tracking | Not implemented | Add SignalR or polling in future iteration |
| Email notifications | Not implemented | Integrate with SendGrid or SMTP via `IEmailSender` |
| SMS notifications | Not implemented | Integrate with Twilio or similar |
| In-app notifications | Partial | Notification entities exist; push delivery not yet wired |
| Report generation (PDF) | Not implemented | Add iTextSharp or FastReport in a future phase |
| Billing / Subscription | Skeleton | Page exists; payment gateway integration needed |
| Super Admin panel | Not implemented | A separate admin area with elevated privileges |
| Pricing page | Not implemented | Static marketing page |
| Staff calendar | Not implemented | Add FullCalendar.js via JS interop |
| Bulk operations | Not implemented | Bulk student import, bulk fee assignment |
| Data backup | Not implemented | Schedule DB export as a background job |
| Audit logging | Not implemented | Add event sourcing or audit table |

---

## Technical Decisions

### Why Blazor WebAssembly?
The original React app is a full SPA with client-side routing, interactive forms, charts, and real-time features. Blazor WebAssembly provides the closest equivalent SPA experience in the .NET ecosystem.

### Why SQLite by default?
Zero configuration is required for local development. Developers can run the app immediately without installing SQL Server. EF Core makes it trivial to switch to SQL Server or PostgreSQL.

### Why BCrypt?
Industry-standard password hashing that is resistant to brute-force attacks. The original Supabase Auth uses GoTrue which also uses bcrypt.

### Why AutoMapper?
Reduces boilerplate for mapping between domain entities and DTOs. The mapping profile in `Application/Mappings/MappingProfile.cs` centralizes all transformations.

### Why Serilog?
Structured logging with sink support (Console, File, Seq, Application Insights). Matches production observability requirements better than the built-in logger alone.

---

## Not Migrated (Out of Scope)

1. **Supabase-specific features:** Realtime subscriptions, Edge Functions runtime (Deno), PostgREST auto-API
2. **shadcn-ui components:** Blazor uses its own component model; a Blazor component library (e.g., MudBlazor or Radzen) can be added
3. **Tailwind CSS:** Not included in the Blazor project; can be added via a build pipeline
4. **Vitest / Playwright tests:** .NET unit tests (xUnit) and E2E tests (Playwright for .NET) should be added in a follow-up
5. **Supabase Storage bucket policies:** Replaced by role-based authorization in the API

---

## Recommended Next Steps

1. **Add xUnit tests** for services in `GurukulPro.Application`
2. **Add EF Core query filters** for tenant isolation at DB level
3. **Add MudBlazor or Radzen** UI component library for richer Blazor components
4. **Integrate Leaflet map** via JS interop for transport tracking
5. **Add SignalR** for real-time notifications
6. **Add email/SMS** notification delivery
7. **Add PDF generation** for fee receipts and reports
8. **Switch to PostgreSQL** for production (closest to original Supabase/PostgreSQL)
9. **Add GitHub Actions** CI/CD pipeline for dotnet build + test + publish
10. **Containerize** with Docker for consistent deployment
