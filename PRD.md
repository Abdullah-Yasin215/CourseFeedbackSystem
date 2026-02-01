# Project Requirement Document (PRD)
## Course Feedback Management System

### 1. Introduction
The Course Feedback Management System is a web application designed to collect and manage student feedback for various courses. It is built using **ASP.NET Core** (ABP Framework) for the backend and **Angular** for the frontend.

### 2. Objectives
- Enable students to provide rated feedback and comments for courses.
- Allow administrators to manage courses and view/manage feedback.
- Ensure data integrity and access control through role-based permissions.
- Provide a responsive and user-friendly interface.

### 3. Functional Requirements

#### 3.1. Course Management
- **Entity**: `Course`
- **Fields**:
  - `Id` (GUID)
  - `Name` (Required, String, Max 256)
  - `Description` (String)
  - `IsActive` (Boolean)
- **Operations**:
  - **Create**: Add new courses.
  - **Read**: List courses with pagination and search (Name/Description).
  - **Update**: Edit course details.
  - **Delete**: Remove courses.
- **Permissions**: `Pages.Courses`

#### 3.2. Feedback Management
- **Entity**: `Feedback`
- **Fields**:
  - `Id` (GUID)
  - `CourseId` (Required, GUID, ForeignKey)
  - `Rating` (Required, Range 1-5)
  - `Comment` (Required, String)
  - `AttachmentPath` (String, Optional)
  - `CreationTime` (Audited)
- **Operations**:
  - **Create**: Submit feedback.
    - **Constraint**: `App.Feedback.MaxFeedbackPerCourse` (Tenant Setting). Prevents creation if feedback count >= limit (Default 10).
  - **Read**: List feedback with pagination, sorting, and search (Comment/Course Name).
  - **Update**: Edit feedback (Admin/Owner).
  - **Delete**: Remove feedback.
- **Permissions**: `Pages.Feedbacks`

#### 3.3. File Upload
- Allow uploading of proof documents (Screenshot/PDF) for feedback.
- **Formats**: .pdf, .jpg, .png.
- **Max Size**: 5MB (Configured in Controller).
- **Display**: Link to download/view the file in the Feedback list.

#### 3.4. Dashboard
- Display key statistics on the Home page.
- **Metrics**:
  - Top 5 Courses by Average Rating.
  - Total Feedback Count.

#### 3.5. Background Jobs
- **FeedbackReminderWorker**:
  - Runs daily (Hangfire).
  - Checks Active Courses.
  - Logs a warning if no feedback received in the last 10 days.

#### 3.6. Application Settings
- `App.Feedback.MaxFeedbackPerCourse`: Tenant-level setting to limit feedback volume per course.

### 4. Technical Stack
- **Backend**: ASP.NET Core 8.x / ABP Framework
- **Frontend**: Angular 18+ / PrimeNG
- **Database**: SQL Server (LocalDB)
- **Authentication**: ABP Identity (JWT/Cookie)

### 5. Enhancement Checklist
- [x] Full CRUD for Course & Feedback.
- [x] Server-side Validation.
- [x] Angular PrimeNG Data Tables (Pagination, Sorting).
- [x] Search Functionality on Lists.
- [x] File Upload (Proof Document).
- [x] Role & Permission Management (`Pages.Courses`, `Pages.Feedbacks`).
- [x] Background Job for Inactive Feedback detection.
- [x] Dashboard Stats.

### 6. User Interface
- **Theme**: Modern, responsive layout (ABP Basic Theme / PrimeNG).
- **Modals**: Use `p-dialog` for Create/Edit forms to ensure a smooth UX.
