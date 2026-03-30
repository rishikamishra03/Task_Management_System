# Task Management System (Full-Stack + MVC)

A modern, high-performance Task Management Web Application built with **.NET Core 10** and **Angular 19**. This project demonstrates proficiency in both **Single Page Applications (SPA)** and **Server-Side Rendering (SSR)** architectures.

## Overview

This repository contains two distinct user interfaces that share a unified backend service:

1.  **Angular Frontend**: A highly interactive, dynamic client-side application.
2.  **MVC Dashboard**: A robust, server-side rendered interface for management.

---

## Tech Stack

### Backend
- **Framework**: .NET Core 10 (Web API + MVC)
- **Database**: Entity Framework Core (In-Memory)
- **Architecture**: Layered (Controller ➔ Service ➔ Repository)
- **Validation**: DataAnnotations & Model State Validation

### Frontend
- **Framework**: Angular 19
- **Logic**: Reactive Forms, HttpClient, Angular Router

---

## Getting Started


### 1. Run the Backend (API & MVC)
```bash
cd Backend/TaskManagerAPI
dotnet run
```
*The server will typically start on **`http://localhost:5242`**.*

### 2. Run the Frontend (Angular)
```bash
cd Frontend
npm install
npm start
```
*The application will be available at **`http://localhost:4200`**.*

---

## Access Points

| Component | URL |
| :--- | :--- |
| **Angular App** | [http://localhost:4200](http://localhost:4200) |
| **MVC Dashboard** | [http://localhost:5242/TasksMvc](http://localhost:5242/TasksMvc) |
| **Swagger UI** | [http://localhost:5242/swagger](http://localhost:5242/swagger) |

---

## Features

- **Multi-Interface**: Switch between a modern SPA and a traditional MVC layout.
- **Shared State**: Data added in Angular is instantly reflected in MVC and vice-versa.
- **Full CRUD**: Create, Read, Update, and Delete tasks with ease.
- **Status Toggling**: Mark tasks as "Completed" or "Pending" with visual badges.
- **Responsive Design**: Premium dark-mode aesthetics with mobile-friendly layouts.

---

