# Advanced Personal Finance & Wealth Tracker

A heavyweight, **local-only** personal finance management application built with **.NET MAUI** targeting **.NET 10**. All financial data is stored securely on-device using SQLite, with sensitive credentials protected by the platform's secure storage (Keychain / KeyStore / DPAPI).

---

## Features

- **Multi-Account Management** — Create and manage Checking, Savings, Credit, Investment, and Cash accounts
- **Transaction Tracking** — Record income, expenses, and transfers with categories, descriptions, and dates
- **Automatic Balance Calculation** — Account balances update in real-time when transactions are added or deleted
- **Secure PIN Storage** — Protect your app with a user PIN stored via the MAUI SecureStorage API
- **Pull-to-Refresh** — Swipe down on any list to refresh the data
- **Swipe-to-Delete** — Remove accounts or transactions with a quick swipe gesture
- **100% Offline** — No cloud dependency; all data lives in `FileSystem.AppDataDirectory`
- **Cross-Platform** — Runs on Android, iOS, macOS (Catalyst), and Windows from a single codebase

## Supported Platforms

| Platform | Minimum Version |
|---|---|
| Android | API 21 (Lollipop) |
| iOS | 15.0 |
| macOS (Catalyst) | 15.0 |
| Windows | 10.0.17763 (1809) |

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 10 / .NET MAUI |
| Architecture | MVVM (Model-View-ViewModel) |
| MVVM Toolkit | [CommunityToolkit.Mvvm 8.4](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) |
| Database | [SQLite via sqlite-net-pcl 1.9](https://github.com/praeclarum/sqlite-net) |
| SQLite Runtime | SQLitePCLRaw.bundle_green 2.1 |
| Secure Storage | [MAUI SecureStorage API](https://learn.microsoft.com/dotnet/maui/platform-integration/storage/secure-storage) |
| XAML Compilation | Source-generated (`MauiXamlInflator = SourceGen`) |
| Language | C# 14 (preview — enables `field` keyword for partial properties) |

---

## Getting Started

### Prerequisites

| Requirement | Details |
|---|---|
| .NET SDK | **10.0.100** or later |
| IDE | Visual Studio 2022 17.14+ / VS Code with C# Dev Kit / JetBrains Rider 2025.1+ |
| Workloads | `maui`, `android`, `ios`, `maccatalyst` (install via `dotnet workload install maui`) |

### Clone & Run

```bash
git clone https://github.com/marufbillah1996/AdvancedPersonalFinance-WealthTrackerApplication.git
cd AdvancedPersonalFinance-WealthTrackerApplication
```

**Visual Studio:**
Open `MauiApp.sln`, select a target platform from the toolbar, and press **F5**.

**CLI:**
```bash
# Android
dotnet build MauiApp/MauiApp.csproj -f net10.0-android

# Windows
dotnet build MauiApp/MauiApp.csproj -f net10.0-windows10.0.19041.0

# iOS (requires macOS)
dotnet build MauiApp/MauiApp.csproj -f net10.0-ios

# macOS Catalyst (requires macOS)
dotnet build MauiApp/MauiApp.csproj -f net10.0-maccatalyst
```

---

## Project Structure

```
MauiApp/
├── Models/                     # Data models with SQLite attributes
│   ├── Account.cs              # Financial account entity
│   └── Transaction.cs          # Transaction entity (FK → Account)
├── ViewModels/                 # CommunityToolkit.Mvvm ObservableObjects
│   ├── AccountsViewModel.cs    # Accounts list + create/delete logic
│   └── TransactionsViewModel.cs# Per-account transactions + CRUD
├── Views/                      # XAML pages (ContentPage)
│   ├── AccountsPage.xaml/.cs   # Account list UI + add-account form
│   └── TransactionsPage.xaml/.cs# Transaction list UI + add-transaction form
├── Services/                   # Data-access and platform services
│   ├── DatabaseService.cs      # SQLite async connection + CRUD
│   └── SecureStorageService.cs # PIN set/get/validate via SecureStorage
├── Converters/                 # IValueConverter implementations
│   └── TypeToSignConverter.cs  # Maps "Income" → "+", others → "-"
├── Platforms/                  # Platform-specific entry points
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
├── Resources/                  # Fonts, images, styles, raw assets
│   ├── Styles/Colors.xaml
│   ├── Styles/Styles.xaml
│   └── Images/
├── App.xaml / App.xaml.cs      # Application root + global resources
├── AppShell.xaml / AppShell.cs # Shell navigation + route registration
├── MauiProgram.cs              # DI container + MAUI builder config
└── MauiApp.csproj              # Multi-targeted project file
```

---

## Documentation

Detailed documentation is available in the [`docs/`](docs/) folder:

| Document | Description |
|---|---|
| [Architecture Overview](docs/architecture.md) | MVVM layers, DI registration, navigation flow |
| [Database Schema](docs/database-schema.md) | Entity definitions, relationships, SQLite attributes |
| [API Reference](docs/api-reference.md) | Public service methods and ViewModel commands |
| [User Guide](docs/user-guide.md) | End-user walkthrough of every feature |
| [Contributing](docs/contributing.md) | Build instructions, coding conventions, PR process |

---

## License

This project is provided for educational and personal use. See [LICENSE](LICENSE) for details.
