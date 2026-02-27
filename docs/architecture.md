# Architecture Overview

This document describes the technical architecture of the Advanced Personal Finance & Wealth Tracker application.

---

## Architectural Pattern — MVVM

The app follows the **Model-View-ViewModel (MVVM)** pattern, enforced by the [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) source-generator library.

```
┌──────────────────────────────────────────────────────────────┐
│                          VIEWS                               │
│  AccountsPage.xaml ──────────── TransactionsPage.xaml        │
│        │ (data-binding)                │ (data-binding)      │
│        ▼                               ▼                     │
│  AccountsViewModel ──────────── TransactionsViewModel        │
│        │ (dependency injection)        │                     │
│        ▼                               ▼                     │
│            DatabaseService    SecureStorageService            │
│                 │                                            │
│                 ▼                                            │
│         SQLite (finance_tracker.db3)                         │
│         FileSystem.AppDataDirectory                          │
└──────────────────────────────────────────────────────────────┘
```

### Layer Responsibilities

| Layer | Folder | Responsibility |
|---|---|---|
| **Model** | `Models/` | Plain C# classes decorated with SQLite attributes. No business logic. |
| **View** | `Views/` | XAML pages that define the UI. Minimal code-behind — only navigation glue and `InitializeComponent`. |
| **ViewModel** | `ViewModels/` | State + commands. Uses `[ObservableProperty]` (partial properties) and `[RelayCommand]` for zero-boilerplate reactivity. |
| **Service** | `Services/` | Data access (SQLite) and platform integration (SecureStorage). Injected via constructor DI. |
| **Converter** | `Converters/` | `IValueConverter` implementations used in XAML bindings. |

---

## Dependency Injection

All wiring is done in `MauiProgram.cs` using the built-in `Microsoft.Extensions.DependencyInjection` container:

```csharp
// Services — Singleton (one database connection for the app lifetime)
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<SecureStorageService>();

// ViewModels — Transient (fresh state per navigation)
builder.Services.AddTransient<AccountsViewModel>();
builder.Services.AddTransient<TransactionsViewModel>();

// Views — Transient (resolved with their ViewModel via constructor injection)
builder.Services.AddTransient<AccountsPage>();
builder.Services.AddTransient<TransactionsPage>();
```

**Why Singleton for services?** `DatabaseService` lazily initializes a single `SQLiteAsyncConnection` — creating multiple connections to the same file wastes resources and risks locking conflicts.

**Why Transient for ViewModels/Views?** Each navigation should start with a clean ViewModel state (empty form fields, fresh data load).

---

## Navigation

The app uses **.NET MAUI Shell** for navigation.

### Route Map

| Route | Page | Description |
|---|---|---|
| `AccountsPage` | `AccountsPage` | Root shell content — always visible |
| `TransactionsPage` | `TransactionsPage` | Push-navigated from `AccountsPage` |

### Navigation Flow

```
AppShell (root)
  └── AccountsPage  ──tap account──▶  TransactionsPage?AccountId={id}&AccountName={name}
```

The `TransactionsPage` receives parameters via `IQueryAttributable.ApplyQueryAttributes()`, which the `TransactionsViewModel` implements:

```csharp
public void ApplyQueryAttributes(IDictionary<string, object> query)
{
    if (query.TryGetValue("AccountId", out var id))
        AccountId = Convert.ToInt32(id);

    if (query.TryGetValue("AccountName", out var name))
        AccountName = name?.ToString() ?? string.Empty;
}
```

### Route Registration

Routes are registered in `AppShell.xaml.cs`:

```csharp
Routing.RegisterRoute(nameof(TransactionsPage), typeof(TransactionsPage));
```

---

## Data Flow — Adding a Transaction (Example)

1. User fills in the form on `TransactionsPage` and taps **"Add Transaction"**.
2. The `Button.Command` binding invokes `AddTransactionCommand` on `TransactionsViewModel`.
3. The `[RelayCommand]` source generator wired `AddTransactionAsync()`:
   - Validates input (`NewAmount != 0`, `NewType` not empty).
   - Creates a `Transaction` model and calls `DatabaseService.SaveTransactionAsync()`.
   - Fetches the parent `Account`, adjusts `Balance` (+Income / −Expense), and saves it.
   - Resets all form fields to defaults.
   - Calls `LoadTransactionsAsync()` to refresh the list.
4. The `ObservableCollection<Transaction>` notifies the `CollectionView`, which re-renders.

---

## XAML Source Generation

The project uses `<MauiXamlInflator>SourceGen</MauiXamlInflator>`, which generates C# code from XAML at compile time instead of parsing XAML at runtime. Benefits:

- **Faster startup** — no runtime XAML parsing
- **Compile-time type safety** — XAML errors become build errors
- **Smaller binary** — no need to embed raw XAML strings

---

## Secure Storage Architecture

The `SecureStorageService` wraps the MAUI `SecureStorage.Default` API, which delegates to each platform's secure vault:

| Platform | Backend |
|---|---|
| Android | Android KeyStore (encrypted SharedPreferences) |
| iOS / macOS | Keychain Services |
| Windows | DPAPI (Data Protection API) |

Data stored via `SecureStorage` is **encrypted at rest** and **inaccessible to other apps**.
