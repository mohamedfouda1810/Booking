# 🏨 Luxury Villa Booking System

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-blue)
![Stripe](https://img.shields.io/badge/Payment-Stripe-635bff)
![License](https://img.shields.io/badge/license-MIT-green)

A comprehensive full-stack web application designed for booking luxury villas and accommodations. This system streamlines the reservation process with real-time availability checks, secure payment processing, and a powerful administrative dashboard for property management.

---

## ✨ Key Features

### 👤 User/Customer Portal
* **Browse Properties:** Filter villas by price, amenities, and occupancy.
* **Real-time Booking:** Check availability instantly for selected dates.
* **Secure Payments:** Integrated **Stripe** checkout for safe and easy transactions.
* **Booking History:** View past and upcoming reservations.

### 🛡️ Admin Dashboard
* **Property Management:** Create, update, and delete villa listings with image uploads.
* **Amenity Control:** Manage available amenities (Pool, WiFi, Parking, etc.).
* **Booking Oversight:** View all bookings, approve/cancel reservations, and track status.
* **Financial Reports:** Visual charts tracking revenue and occupancy rates.

---

## 🛠️ Technology Stack

* **Backend:** ASP.NET Core (.NET 8)
* **Database:** SQL Server (Entity Framework Core)
* **Frontend:** [ Razor Pages] 
* **Authentication:** ASP.NET Core Identity
* **Payments:** Stripe API
* **Architecture:** Repository Pattern & Unit of Work

---

## 📂 Project Architecture

The solution uses a modular architecture to separate concerns and ensure scalability:

```text
├── Booking.Domain/        # Entities and Database Models
├── Booking.Application/   # Business Logic, Services, and Interfaces
├── Booking.Infrastructure/ # Data Access, Repositories, Migrations
├── Booking.Web/           # Controllers, Views/Client App
└── Booking.Utility/       # Helper functions and Constants
