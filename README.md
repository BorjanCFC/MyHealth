# MyHealth

MyHealth is a personal health web application that helps users keep important health information organized in one place. It’s designed as a simple dashboard for tracking items like health notes, measurements, medications, and appointments, so you can review your history over time and stay on top of day-to-day health routines.

## Tech Stack

- **Backend:** C# (.NET / ASP.NET)
- **Frontend:** HTML, CSS
- **Client scripting:** JavaScript (minimal)

## Features

- Store and manage personal health information in a structured way
- Track health-related entries over time (e.g., measurements, notes, or logs)
- Manage medication and appointment reminders (basic planning/overview)
- Clean, lightweight web UI built with HTML/CSS
- Built on a C# backend suitable for adding authentication and database storage

## Project Structure

A typical layout for this type of project looks like:

- `Controllers/` – Request handling / endpoints (MVC pattern, if used)
- `Models/` – Data models and view models
- `Views/` – UI templates (MVC Views, if used)
- `Pages/` – Razor Pages (if the project uses Razor Pages instead of MVC Views)
- `wwwroot/` – Static assets such as CSS, JavaScript, and images
- `Data/` – Database context and data-access logic (common with EF Core)
- `Migrations/` – Database migrations (if Entity Framework Core is used)

