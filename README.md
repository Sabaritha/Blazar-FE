# 🗓️ BlazorWasm Event Manager

A Blazor WebAssembly application for managing events, tracking attendance, and monitoring user sessions. Built with performance, usability, and extensibility in mind — with Copilot as a development partner throughout.

---

## ✨ Key Features

- **Event Card Component** with edit capability and two-way binding
- **Routing Error Handling** for non-existent pages
- **Optimized Event List Rendering** for large datasets
- **User Session Tracker** to monitor active users
- **Attendance Tracker** to monitor attendees for each event

---

## 🤖 Copilot's Role in Development

This project was built collaboratively with Microsoft Copilot, who assisted at every major step:

### 1. 🧩 Event Card Component with Edit & Two-Way Binding

**Goal:** Create a reusable component to display and edit event details inline.

**Copilot's Contribution:**
- Suggested a clean `EventCard.razor` structure with `@bind` for two-way data binding.
- Helped implement conditional rendering for edit mode vs. view mode.


### 2. 🚧 Routing Error Handling

**Goal:** Prevent app crashes when navigating to invalid routes.

**Copilot's Contribution:**
- Identified the need for a fallback route using Router's `NotFound` template.
- Suggested a friendly 404 page with navigation options.


### 3. 🐢 Performance Optimization for Large Event Lists

**Goal:** Improve rendering speed when displaying hundreds of events.

**Copilot's Contribution:**
- Use `StreamEventsAsync` to display each event as it loads instead of waiting on all an block the UI.


### 4. 👤 User Session Tracker

**Goal:** Track active users and session durations.

**Copilot's Contribution:**
- Designed a `SessionService` to store users registed events.


### 5. 🧾 Attendance Tracker

**Goal:** Display attendees grouped by event with dynamic headers.

**Copilot's Contribution:**
- Helped reuse `RegistrationModel` and avoid redundant data structures.

- Generated Razor markup to group attendees by `event.Id` and fetch event details via `EventService`.