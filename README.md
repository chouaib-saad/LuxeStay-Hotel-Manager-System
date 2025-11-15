# LuxeStay Hotel Manager System

A professional hotel management system built with ASP.NET Core 8.0 and MySQL, designed to streamline hotel operations including client management, room inventory, and reservation handling.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Database Configuration](#database-configuration)
- [Running the Application](#running-the-application)
- [Project Structure](#project-structure)
- [Usage](#usage)
- [Deployment](#deployment)
- [License](#license)

## Overview

LuxeStay Manager is a full-featured hotel management solution that provides hotel owners and staff with comprehensive tools to manage daily operations. The system features a modern, responsive user interface with glassmorphism design elements, ensuring an elegant and intuitive user experience across all devices.

## Features

### Client Management
- Register and maintain guest profiles
- Track contact information and booking history
- Search and filter client records
- View detailed client information

### Room Inventory
- Manage room catalog with detailed information
- Track room availability status
- Define room types and pricing
- Update room configurations

### Reservation System
- Create and manage bookings
- Real-time availability checking
- Automatic price calculation
- Reservation modification and cancellation
- Date range validation

### User Interface
- Responsive design for desktop, tablet, and mobile devices
- Modern glassmorphism aesthetic
- Smooth animations and transitions
- Intuitive navigation

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12
- **Architecture**: MVC (Model-View-Controller)
- **ORM**: Entity Framework Core 9.0.10
- **Database Provider**: Pomelo.EntityFrameworkCore.MySql 9.0.0

### Frontend
- **Framework**: Razor Pages
- **CSS Framework**: Bootstrap 5
- **JavaScript**: jQuery 3.x
- **Form Validation**: jQuery Validation
- **Custom Styling**: CSS3 with Glassmorphism effects

### Database
- **RDBMS**: MySQL 8.0+
- **Data Provider**: MySql.Data 9.5.0

### Development Tools
- **Code Generation**: Microsoft.VisualStudio.Web.CodeGeneration.Design 9.0.0
- **Scaffolding**: Entity Framework Core Tools
- **IDE**: Visual Studio 2022 / Visual Studio Code

## System Requirements

### Development Environment
- .NET SDK 8.0 or later
- MySQL Server 8.0 or later
- Visual Studio 2022 (recommended) or Visual Studio Code
- Git for version control

### Runtime Environment
- Windows Server 2019+ / Linux / macOS
- .NET Runtime 8.0
- MySQL Server 8.0+
- IIS 10+ / Nginx / Apache (for production deployment)

## Installation

### Step 1: Clone the Repository

```bash
git clone https://github.com/chouaib-saad/LuxeStay-Hotel-Manager-System.git
cd LuxeStay-Hotel-Manager-System
```

### Step 2: Restore NuGet Packages

```bash
doten
