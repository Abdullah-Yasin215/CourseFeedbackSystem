# Course Feedback System

A robust, full-stack web application designed to manage and analyze student feedback for educational courses. This system leverages the **ABP Framework** with **ASP.NET Core** for the backend and **Angular** for the frontend, ensuring a scalable and modern architecture.

## Features

*   **Interactive Dashboard**: Visualize real-time statistics including "Most Active Course", average ratings, and feedback trends.
*   **Feedback Management**:
    *   Submit feedback with 5-star ratings and rich text comments.
    *   File upload support for supplementary attachments.
    *   Edit/Delete capabilities based on user permissions.
*   **Course Administration**: Manage course listings (Active/Inactive states).
*   **Background Processing**: Automated background workers (using Hangfire/Quartz) to identify and flag courses that haven't received feedback in the last 10 days.
*   **Role-Based Security**: Secure access control for Admin and Default users.
*   **Containerized Deployment**: Fully Dockerized environment for consistent deployment across platforms.

## Setup Instructions

### Prerequisites
*   [Docker Desktop](https://www.docker.com/products/docker-desktop) (for Docker setup)
*   **OR**
*   [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
*   [Node.js (v20+)](https://nodejs.org/)
*   [SQL Server](https://www.microsoft.com/sql-server/)

### Option 1: Run with Docker (Fastest)

1.  Navigate to the project root directory.
2.  Run the application using Docker Compose:
    ```bash
    docker-compose up --build -d
    ```
3.  Access the application:
    *   **Frontend**: [http://localhost:4200](http://localhost:4200)
    *   **API / Swagger**: [http://localhost:8080/swagger](http://localhost:8080/swagger)

### Option 2: Local Development

**Backend:**
1.  Navigate to `aspnet-core/src/CourseFeedbackSystem.Web.Host`.
2.  Update `appsettings.json` with your SQL Server connection string.
3.  Run the backend:
    ```bash
    dotnet run
    ```

**Frontend:**
1.  Navigate to `angular`.
2.  Install dependencies:
    ```bash
    yarn install
    ```
3.  Start the server:
    ```bash
    ng serve
    ```

## Sample Credentials

Use the following default credentials to log in. **Please change the password after your first login.**

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `admin` | `123qwe` |

## Summary of AI Usage

This project was accelerated using **Antigravity**, an advanced AI coding agent by Google DeepMind. Key contributions include:

1.  **Code Generation**:
    *   Generated the comprehensive Backend architecture (Entities, DTOs, AppServices) for `Course` and `Feedback` domains.
    *   Created the Frontend Angular components, including the dynamic `feedbacks.component` and the visualized `home.component` (Dashboard).
2.  **Infrastructure & DevOps**:
    *   Authored the `Dockerfile` configurations for both .NET and Angular applications.
    *   Orchestrated the solution with `docker-compose.yml`, including health checks and dependency management.
3.  **Debugging & Optimization**:
    *   Resolved localized build errors and file locking issues in the .NET environment.
    *   Fixed frontend build scripts and path configurations.
4.  **Feature Logic**:
    *   Implemented the **Background Worker** logic to track feedback frequency.
    *   Designed the permissions structure for secure resource access.

## Screenshots

> *Add your screenshots here*

![Dashboard Mockup](path/to/dashboard.png)
*(The dashboard showing course statistics and highlights)*

![Feedback Form](path/to/feedback-form.png)
*(The modal for submitting new course feedback)*
