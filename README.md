# Personal Task Manager

A responsive, accessible full-stack web application built with **.NET 10 Blazor** and **C#** that helps students and busy professionals organize daily responsibilities, deadlines, and priorities in one secure workspace.

## Project Links
* **Live Application (Render):** [Render](https://personal-task-manager-h83g.onrender.com)
* **Project Management (Trello):** [Trello Board](https://trello.com/b/AD9Seh2d/cse325-team-project)
* **User Documentation:** [USER_GUIDE.md](./USER_GUIDE.md) (also available in-app at `/guide`)

## Key Features
* **Secure User Accounts:** Registration, login, email/password management, and GDPR-style personal data download/deletion powered by **ASP.NET Core Identity**.
* **Full Task CRUD:** Create, view, inline-edit, complete, and delete personal tasks scoped strictly to the logged-in user.
* **Priorities, Deadlines & Filtering:** Assign Low/Medium/High priorities, track due dates (with automatic overdue highlighting), and filter by custom categories or completion status.
* **Responsive & Accessible (WCAG 2.2 Level AA):** Adapts across mobile, tablet, and desktop viewports with keyboard navigation, semantic landmarks, and a persistent Light/Dark mode toggle.

## Tech Stack
* **Frontend & Backend:** .NET 10 Blazor Web App (Interactive Server & SSR)
* **Authentication:** ASP.NET Core Identity
* **Database:** PostgreSQL hosted on **Neon** (via Entity Framework Core & Npgsql)
* **Deployment:** Docker container hosted on **Render**

## Running Locally
1. Clone this repository and open the project folder.
2. Add your Neon `.NET` connection string to `appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=your-neon-host;Database=neondb;Username=your_user;Password=your_password;SSL Mode=Require;Trust Server Certificate=true"
     }
   }
   ```
3. Run `dotnet run` (Entity Framework Core will automatically apply migrations on startup).

## Team Members

- Member 1: Kell Brine (alias for privacy)