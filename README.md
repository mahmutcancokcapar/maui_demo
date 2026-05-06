# NPMS Mobile — Permit Tracking Demo

A cross-platform mobile application built with **.NET MAUI** demonstrating a permit lifecycle management system for the natural resources and petroleum sector. The application covers the full workflow from permit application submission through multi-stage regulatory review to license issuance.

This project was built as a portfolio demonstration of production-level .NET MAUI development, translating a domain-specific Figma-style design system into a polished, maintainable mobile application.

---

## Screenshots

<p align="center">
  <img src="assets/images/dashboard.png" width="22%" />
  &nbsp;
  <img src="assets/images/applications.png" width="22%" />
  &nbsp;
  <img src="assets/images/application-detail.png" width="22%" />
  &nbsp;
  <img src="assets/images/profile.png" width="22%" />
</p>

<p align="center">
  <img src="assets/images/new-application-step1.png" width="22%" />
  &nbsp;
  <img src="assets/images/new-application-step2.png" width="22%" />
  &nbsp;
  <img src="assets/images/new-application-step3.png" width="22%" />
</p>

---

## Features

- **Login screen** with mock credential validation and loading state
- **Dashboard** with live statistics (active permits, pending review, approved, rejected) and a recent applications feed
- **Application list** with full-text search across reference number, company name, and block number, plus single-tap status filter chips and inline dot status indicators
- **Application detail** with a custom 4-stage `StepTrackerView` control reflecting real regulatory workflow stages: Submitted → Under Review → Authority Approval → License Issued
- **Multi-step new application form** with permit type selection, block/location entry, and a review summary before submission
- **Profile page** with user information and sign-out flow
- **Shell navigation** with tab bar and modal push routes for detail and creation screens

---

## Technology Stack

| Layer | Technology |
|---|---|
| Framework | .NET 10, .NET MAUI |
| Language | C# 13, XAML |
| MVVM | CommunityToolkit.Mvvm 8.x (`[ObservableProperty]`, `[RelayCommand]`, source generators) |
| Navigation | Shell navigation with tab bar + registered modal routes |
| Dependency Injection | `Microsoft.Extensions.DependencyInjection` via `MauiApp.CreateBuilder` |
| Data | In-memory mock service via `IApplicationService` interface |
| Platforms | Android, iOS, macOS Catalyst, Windows |

---

## Architecture

The project follows a clean MVVM structure with a service abstraction layer, allowing the mock implementation to be swapped for a real REST or GraphQL backend with no changes to the ViewModel or UI layers.

```
maui_demo/
├── Controls/
│   └── StepTrackerView.cs          # Code-only custom control, BindableProperty-driven
├── Converters/
│   ├── StatusToColorConverter.cs
│   ├── StatusToBgColorConverter.cs
│   ├── StatusToStringConverter.cs
│   ├── StatusToIsRejectedConverter.cs
│   ├── PermitTypeToStringConverter.cs
│   ├── StringToBoolConverter.cs
│   ├── InverseBoolConverter.cs
│   └── NewApplicationConverters.cs  # TypeBorder, TypeRadioFill, BoolToStep*
├── Models/
│   ├── AppUser.cs
│   ├── ApplicationStatus.cs         # enum
│   ├── DashboardStats.cs
│   └── PermitApplication.cs
├── Pages/
│   ├── LoginPage.xaml(.cs)
│   ├── DashboardPage.xaml(.cs)
│   ├── ApplicationsPage.xaml(.cs)
│   ├── ApplicationDetailPage.xaml(.cs)
│   ├── NewApplicationPage.xaml(.cs)
│   └── ProfilePage.xaml(.cs)
├── Services/
│   ├── IApplicationService.cs       # Interface contract
│   └── MockApplicationService.cs   # 10 realistic UAE permit records
├── ViewModels/
│   ├── BaseViewModel.cs             # IsBusy, Title, IsNotBusy
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── ApplicationsViewModel.cs
│   ├── ApplicationDetailViewModel.cs
│   ├── NewApplicationViewModel.cs
│   └── ProfileViewModel.cs
├── Resources/
│   └── Styles/
│       ├── Colors.xaml              # Full design token set
│       └── Styles.xaml             # Typed styles: Card, Button variants, Labels
├── App.xaml(.cs)
├── AppShell.xaml(.cs)              # DI-constructed Shell with tab bar + modal routes
└── MauiProgram.cs                  # DI registrations, service + page + ViewModel wiring
```

### Key Design Decisions

**Interface-backed service layer.** `IApplicationService` defines the contract. `MockApplicationService` implements it with realistic seed data. Replacing it with a real HTTP client requires only a new implementation registered in `MauiProgram.cs`.

**DI-first Shell construction.** `AppShell` accepts `IServiceProvider` and constructs `ShellContent` instances from DI-resolved page instances. This ensures all pages and their ViewModel dependencies are correctly injected throughout the application lifecycle.

**Source-generated MVVM.** All observable properties and commands use CommunityToolkit.Mvvm source generators (`[ObservableProperty]`, `[RelayCommand]`), eliminating boilerplate and keeping ViewModels concise.

**Code-only custom control.** `StepTrackerView` is a `ContentView` subclass built entirely in C#. It exposes `Steps` (string[]), `CurrentStep` (int), and `IsRejected` (bool) as `BindableProperty` instances, rebuilding its visual tree on any property change. This approach avoids XAML/code-behind split for a purely programmatic layout.

---

## Domain Context

The application models a subset of the workflow found in **Natural Resources Permit Management Systems (NPMS)** — government-to-industry platforms that govern exploration and production licensing for petroleum resources. The permit lifecycle stages reflected in the step tracker correspond to real regulatory checkpoints:

1. **Submitted** — Application received and queued
2. **Under Review** — Technical and legal review by compliance officers
3. **Authority Approval** — Forwarded to Ministry / Federal Authority for sign-off
4. **License Issued** — Permit granted and operational

Mock data includes 10 records across UAE operational contexts (Abu Dhabi Offshore, Al Dhafra, Ruwais, Fujairah Coastal Zone) representing companies at each stage of the workflow.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET MAUI workload](https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation)
- Android SDK (API 21+) for Android target
- Xcode 16+ for iOS/macOS targets

```bash
dotnet workload install maui
```

### Build

```bash
# Android
dotnet build maui_demo.csproj -f net10.0-android

# iOS (macOS only)
dotnet build maui_demo.csproj -f net10.0-ios

# Windows
dotnet build maui_demo.csproj -f net10.0-windows10.0.19041.0
```

### Run on Android Emulator

```bash
dotnet build maui_demo.csproj -t:Run -f net10.0-android
```

### Demo Credentials

```
Email:    admin@npms.ae
Password: password123
```

---

## Dependencies

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.Maui.Controls` | 10.0.x | Core MAUI framework |
| `CommunityToolkit.Mvvm` | 8.4.0 | MVVM source generators, ObservableObject, RelayCommand |
| `Microsoft.Extensions.Logging.Debug` | 10.0.0 | Debug logging in development builds |

---

## Testing

The project includes a standalone xUnit test suite (`maui_demo.Tests`) targeting `net10.0` — no MAUI toolchain, no emulator required.

```bash
dotnet test maui_demo.Tests
```

**Test coverage:**

| Class | Tests | What is verified |
|---|---|---|
| `ApplicationFilterTests` | 5 | Search (case-insensitive), status filter, combined filter, no-op |
| `MockApplicationServiceTests` | 3 | `GetStatsAsync` counters, `SubmitApplicationAsync` returns correct record |
| `NewApplicationStepTests` | 4 | Multi-step form `CanGoNext` rules, `SelectedTypeDisplayName` display strings |
| `GoldenApplicationDataTests` | 3 | Seed data reference numbers, record count, status distribution |

**Architecture note:** Filter logic lives in `Services/PermitApplicationFilter.cs` — a pure static class with no MAUI dependencies. `ApplicationsViewModel` delegates to it, which means the business rule "search + status filter" is testable without instantiating a Shell or any platform renderer. This is the same separation that would be preserved if the service layer were replaced with a real REST backend.

**Golden tests** lock the canonical demo data set. Any accidental change to `MockApplicationService` (wrong reference number, reordered records, status mismatch) is caught before it surfaces in a review session.

---



This demo intentionally excludes backend integration to keep the focus on UI and architecture quality. A production build would include:

- REST or GraphQL API client (e.g., `Refit`, `HttpClient` with `System.Text.Json`)
- Secure token-based authentication (OAuth 2.0 / OpenID Connect)
- Azure Active Directory B2C or similar identity provider
- Offline-first local cache with `SQLite` or `LiteDB`
- Push notifications via Firebase Cloud Messaging / APNs
- CI/CD pipeline with App Center or Azure DevOps
- App Store and Google Play deployment configuration
- Accessibility audit and localization (Arabic RTL support for UAE context)
