# Course Feedback Management System

## Project Overview
This project is an **ASP.NET Core + ABP Framework (ASP.NET Boilerplate)** application with an **Angular** frontend.
It manages Courses and Feedback sessions, allows file uploads, and includes a dashboard.

**Features:**
- **Courses**: Manage courses (Create, Edit, Delete, Soft Delete).
- **Feedbacks**: Submit feedback with rating (1-5), comment, and attachment.
- **Tenant Setting**: `App.Feedback.MaxFeedbackPerCourse` limits feedback count per course.
- **Roles & Permissions**: `Pages.Courses`, `Pages.Feedbacks`.
- **Background Job**: Daily check for courses with no feedback in 10 days (Logs to file).
- **Dashboard**: Shows total feedback count and top 5 courses.

## Architecture
- **Backend**: ASP.NET Core 9.0 (ABP Boilerplate module-zero template).
- **Frontend**: Angular 19 + PrimeNG 19.
- **Database**: Entity Framework Core (SQL Server default).
- **Jobs**: BackgroundWorker (configurable with Hangfire).

## Setup Instructions

### 1. Database Setup
The solution requires database migrations for the new entities (Course, Feedback).

1. Open **Package Manager Console** in Visual Studio.
2. Select **Default project**: `CourseFeedbackSystem.EntityFrameworkCore`.
3. Run:
   ```powershell
   Add-Migration Added_Course_Feedback
   Update-Database
   ```
   *Alternatively use CLI:*
   ```bash
   cd aspnet-core/src/CourseFeedbackSystem.EntityFrameworkCore
   dotnet ef migrations add Added_Course_Feedback
   dotnet ef database update
   ```

### 2. Backend Usage
1. Open `CourseFeedbackSystem.sln`.
2. Set `CourseFeedbackSystem.Web.Host` as Startup Project.
3. Run the application.
4. Swagger API will be available at `http://localhost:21021/swagger`.

### 3. Frontend Usage
1. Navigate to `angular` folder.
2. Install dependencies (already done): `npm install`.
3. Run:
   ```bash
   npm start
   ```
4. Application runs at `http://localhost:4200`.

### 4. Permissions
Login as Admin (`admin` / `123qwe` usually).
Go to **Roles** or **Users** and grant:
- `Courses` permission.
- `Feedbacks` permission.

### 5. Settings
The Max Feedback limit is a Tenant Setting.
You can configure it in the Database (`AbpSettings` table) or add a UI for it.
Default is `10`.

## Notes
- **Namespace Fix**: The project was renamed from `Course-Feedback-Management-System` to `CourseFeedbackSystem` to comply with C# standards.
- **File Upload**: Files are stored in `wwwroot/uploads` in the Host project.

## AI Implementation Details
- Used `PeriodicBackgroundWorkerBase` for the daily job as per ABP best practices.
- Implemented `UploadController` for handling file uploads.
- Used `PrimengTableHelper` for grid management in Angular.
