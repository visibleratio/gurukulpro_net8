# Migration Mapping: GurukulPro React/Supabase → .NET 8 / Blazor

This document maps each React component, API endpoint, and data model to its .NET equivalent.

---

## 1. Frontend: React Component → Blazor Page

| React Component | File | Blazor Equivalent | File |
|---|---|---|---|
| Landing/Index | `src/pages/Index.tsx` | Home | `Pages/Home.razor` |
| Login | `src/pages/Login.tsx` | Login | `Pages/Login.razor` |
| School Signup | `src/pages/SchoolSignup.tsx` | SchoolSignup | `Pages/SchoolSignup.razor` |
| Dashboard | `src/pages/Dashboard.tsx` | Dashboard | `Pages/Dashboard.razor` |
| Students List | `src/pages/Students.tsx` | Students | `Pages/Students/Students.razor` |
| Student Profile | `src/pages/StudentProfile.tsx` | StudentProfile | `Pages/Students/StudentProfile.razor` |
| Staff List | `src/pages/Staff.tsx` | Staff | `Pages/Staff/Staff.razor` |
| Staff Profile | `src/pages/StaffProfile.tsx` | StaffProfile | `Pages/Staff/StaffProfile.razor` |
| Finances | `src/pages/Finances.tsx` | Finances | `Pages/Finances/Finances.razor` |
| Notices | `src/pages/Notices.tsx` | Notices | `Pages/Notices/Notices.razor` |
| Create Notice | `src/pages/CreateNotice.tsx` | CreateNotice | `Pages/Notices/CreateNotice.razor` |
| Transport | `src/pages/Transport.tsx` | Transport | `Pages/Transport/Transport.razor` |
| Access Control | `src/pages/Access.tsx` | Access | `Pages/Access/Access.razor` |
| Admissions | `src/pages/Admissions.tsx` | Admissions | `Pages/Admissions/Admissions.razor` |
| Settings | `src/pages/Settings.tsx` | Settings | `Pages/Settings/Settings.razor` |
| App Layout | `src/components/layout/AppLayout.tsx` | MainLayout | `Layout/MainLayout.razor` |
| Sidebar | `src/components/layout/AppSidebar.tsx` | NavMenu | `Layout/NavMenu.razor` |

### State Management Migration

| React Concept | .NET/Blazor Equivalent |
|---|---|
| TanStack React Query (`useQuery`) | `HttpClient` + Blazor component lifecycle (`OnInitializedAsync`) |
| React Query mutations (`useMutation`) | `HttpClient.PostAsync` / `PutAsync` / `DeleteAsync` in event handlers |
| React Context / Zustand | Blazor cascading parameters or scoped services |
| React Router (`useNavigate`) | Blazor `NavigationManager.NavigateTo()` |
| `useEffect` | `OnInitializedAsync`, `OnParametersSetAsync` |
| `useState` | Component fields / `@code` block variables |
| Supabase Auth session | JWT stored in `localStorage` via `Blazored.LocalStorage` |

---

## 2. Backend: Node/Supabase API → ASP.NET Core Controller

| Original Endpoint (Supabase PostgREST) | New .NET Endpoint | Controller |
|---|---|---|
| `GET /rest/v1/students` | `GET /api/students?page=&pageSize=&class=&section=` | `StudentsController` |
| `GET /rest/v1/students?id=eq.{id}` | `GET /api/students/{id}` | `StudentsController` |
| `POST /rest/v1/students` | `POST /api/students` | `StudentsController` |
| `PATCH /rest/v1/students?id=eq.{id}` | `PUT /api/students/{id}` | `StudentsController` |
| `DELETE /rest/v1/students?id=eq.{id}` | `DELETE /api/students/{id}` | `StudentsController` |
| `GET /rest/v1/student_documents` | `GET /api/students/{id}/documents` | `StudentsController` |
| `GET /rest/v1/student_marks` | `GET /api/students/{id}/marks` | `StudentsController` |
| `GET /rest/v1/staff` | `GET /api/staff?category=` | `StaffController` |
| `GET /rest/v1/staff?id=eq.{id}` | `GET /api/staff/{id}` | `StaffController` |
| `POST /rest/v1/staff` | `POST /api/staff` | `StaffController` |
| `PATCH /rest/v1/staff?id=eq.{id}` | `PUT /api/staff/{id}` | `StaffController` |
| `DELETE /rest/v1/staff?id=eq.{id}` | `DELETE /api/staff/{id}` | `StaffController` |
| `GET /rest/v1/staff_access` | `GET /api/staff/access` | `StaffController` |
| `POST /rest/v1/staff_access` | `POST /api/staff/access` | `StaffController` |
| `GET /rest/v1/notices` | `GET /api/notices?isDraft=` | `NoticesController` |
| `GET /rest/v1/notices?id=eq.{id}` | `GET /api/notices/{id}` | `NoticesController` |
| `POST /rest/v1/notices` | `POST /api/notices` | `NoticesController` |
| `PATCH /rest/v1/notices?id=eq.{id}` | `PUT /api/notices/{id}` | `NoticesController` |
| `DELETE /rest/v1/notices?id=eq.{id}` | `DELETE /api/notices/{id}` | `NoticesController` |
| `GET /rest/v1/fee_types` | `GET /api/finance/fee-types` | `FinanceController` |
| `POST /rest/v1/fee_types` | `POST /api/finance/fee-types` | `FinanceController` |
| `GET /rest/v1/fee_records` | `GET /api/finance/fee-records?studentId=` | `FinanceController` |
| `POST /rest/v1/fee_records` | `POST /api/finance/fee-records` | `FinanceController` |
| `GET /rest/v1/expenses` | `GET /api/finance/expenses` | `FinanceController` |
| `POST /rest/v1/expenses` | `POST /api/finance/expenses` | `FinanceController` |
| `GET /rest/v1/bus_routes` | `GET /api/transport/routes` | `TransportController` |
| `POST /rest/v1/bus_routes` | `POST /api/transport/routes` | `TransportController` |
| `GET /rest/v1/vehicles` | `GET /api/transport/vehicles` | `TransportController` |
| `POST /rest/v1/vehicles` | `POST /api/transport/vehicles` | `TransportController` |
| `GET /rest/v1/agenda_events` | `GET /api/agenda` | `AgendaController` |
| `POST /rest/v1/agenda_events` | `POST /api/agenda` | `AgendaController` |
| `GET /rest/v1/admissions` | `GET /api/admissions` | `AdmissionsController` |
| `POST /rest/v1/admissions` | `POST /api/admissions` | `AdmissionsController` |
| `GET /rest/v1/dashboard` (computed) | `GET /api/dashboard/stats` | `DashboardController` |
| Supabase Edge: `create-staff-account` | `POST /api/auth/create-staff-account` | `AuthController` |
| Supabase Auth: `signIn` | `POST /api/auth/login` | `AuthController` |
| Supabase Auth: `signUp` | `POST /api/auth/register` | `AuthController` |

---

## 3. Data Models: Supabase Tables → EF Core Entities

| Supabase Table | EF Core Entity | File |
|---|---|---|
| `schools` | `School` | `Domain/Entities/School.cs` |
| `profiles` | `Profile` | `Domain/Entities/Profile.cs` |
| `students` | `Student` | `Domain/Entities/Student.cs` |
| `student_documents` | `StudentDocument` | `Domain/Entities/StudentDocument.cs` |
| `student_marks` | `StudentMark` | `Domain/Entities/StudentMark.cs` |
| `staff` | `Staff` | `Domain/Entities/Staff.cs` |
| `staff_access` | `StaffAccess` | `Domain/Entities/StaffAccess.cs` |
| `staff_experience` | `StaffExperience` | `Domain/Entities/StaffExperience.cs` |
| `staff_achievements` | `StaffAchievement` | `Domain/Entities/StaffAchievement.cs` |
| `staff_schedule` | `StaffSchedule` | `Domain/Entities/StaffSchedule.cs` |
| `notices` | `Notice` | `Domain/Entities/Notice.cs` |
| `fee_types` | `FeeType` | `Domain/Entities/FeeType.cs` |
| `fee_records` | `FeeRecord` | `Domain/Entities/FeeRecord.cs` |
| `expenses` | `Expense` | `Domain/Entities/Expense.cs` |
| `bus_routes` | `BusRoute` | `Domain/Entities/BusRoute.cs` |
| `route_stops` | `RouteStop` | `Domain/Entities/RouteStop.cs` |
| `vehicles` | `Vehicle` | `Domain/Entities/Vehicle.cs` |
| `agenda_events` | `AgendaEvent` | `Domain/Entities/AgendaEvent.cs` |
| `notifications` | `Notification` | `Domain/Entities/Notification.cs` |
| `admissions` | `Admission` | `Domain/Entities/Admission.cs` |
| `auth.users` (Supabase managed) | `Profile.PasswordHash` + JWT | `Application/Services/AuthService.cs` |

---

## 4. Authentication Migration

| Supabase Auth | .NET Equivalent |
|---|---|
| `supabase.auth.signInWithPassword()` | `POST /api/auth/login` → JWT token issued by `AuthService` |
| `supabase.auth.signUp()` | `POST /api/auth/register` → school + admin profile created |
| Supabase JWT (auto-managed) | `Microsoft.AspNetCore.Authentication.JwtBearer` |
| `supabase.auth.getUser()` | JWT claims (`ClaimsPrincipal`) in controllers |
| Row Level Security (RLS) | `schoolId` claim in JWT → filter all queries by `SchoolId` |
| Supabase session refresh | JWT refresh tokens (POST `/api/auth/refresh`) |
| Edge function `create-staff-account` | `POST /api/auth/create-staff-account` in `AuthController` |

---

## 5. Business Logic Migration

| React Hook / Logic | .NET Service |
|---|---|
| `useStudents.ts` → fetch/CRUD | `IStudentService` / `StudentService` |
| `useStaff.ts` → fetch/CRUD | `IStaffService` / `StaffService` |
| `useNotices.ts` → fetch/CRUD | `INoticeService` / `NoticeService` |
| `useTransport.ts` → fetch/CRUD | `ITransportService` / `TransportService` |
| `useAccess.ts` → staff access | `IStaffService` (access methods) |
| `useDashboard.ts` → KPI stats | `IDashboardService` / `DashboardService` |
| `useSchool.ts` → school profile | `IAuthService` (profile methods) |
| `notificationDispatcher.ts` | Server-side notification creation in services |
| `numberToWords.ts` | `Application/Common/NumberToWords.cs` |
| Photo upload (Supabase Storage) | `wwwroot/uploads/` via `IFormFile` in API |
