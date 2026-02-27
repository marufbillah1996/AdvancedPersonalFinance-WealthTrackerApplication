# Contributing Guide

Thank you for your interest in contributing to the **Advanced Personal Finance & Wealth Tracker**! This document explains how to set up your development environment, follow the coding conventions, and submit changes.

---

## Table of Contents

1. [Development Setup](#development-setup)
2. [Project Conventions](#project-conventions)
3. [Branching Strategy](#branching-strategy)
4. [Making Changes](#making-changes)
5. [Pull Request Process](#pull-request-process)
6. [Adding a New Feature (Walkthrough)](#adding-a-new-feature-walkthrough)

---

## Development Setup

### Prerequisites

| Requirement | Version |
|---|---|
| .NET SDK | 10.0.100 or later |
| Visual Studio | 2022 v17.14+ (with MAUI workload) |
| — or VS Code | With C# Dev Kit + .NET MAUI extensions |
| — or JetBrains Rider | 2025.1+ |

### Install Workloads

```bash
dotnet workload install maui
```

### Clone and Build

```bash
git clone https://github.com/marufbillah1996/AdvancedPersonalFinance-WealthTrackerApplication.git
cd AdvancedPersonalFinance-WealthTrackerApplication
dotnet restore MauiApp/MauiApp.csproj
dotnet build MauiApp/MauiApp.csproj
```

### Run on a Specific Platform

```bash
# Android emulator
dotnet build MauiApp/MauiApp.csproj -f net10.0-android -t:Run

# Windows
dotnet build MauiApp/MauiApp.csproj -f net10.0-windows10.0.19041.0 -t:Run

# iOS simulator (macOS only)
dotnet build MauiApp/MauiApp.csproj -f net10.0-ios -t:Run

# macOS Catalyst (macOS only)
dotnet build MauiApp/MauiApp.csproj -f net10.0-maccatalyst -t:Run
```

---

## Project Conventions

### Folder Structure

| Folder | Purpose | File naming |
|---|---|---|
| `Models/` | Data entities (SQLite) | `{EntityName}.cs` |
| `ViewModels/` | MVVM ViewModels | `{Feature}ViewModel.cs` |
| `Views/` | XAML pages | `{Feature}Page.xaml` + `{Feature}Page.xaml.cs` |
| `Services/` | Data access & platform services | `{Name}Service.cs` |
| `Converters/` | IValueConverter implementations | `{Name}Converter.cs` |
| `Platforms/` | Platform-specific code | Do not add cross-platform logic here |

### Coding Style

- **Language:** C# 14 (preview) — use modern syntax (`file-scoped namespaces`, `collection expressions`, `primary constructors` where appropriate).
- **Nullable:** Enabled project-wide. Use `?` for nullable types and null-check accordingly.
- **MVVM Pattern:**
  - Use `[ObservableProperty]` on **partial properties** (not fields).
  - Use `[RelayCommand]` on **private async Task** methods.
  - ViewModels must inherit from `ObservableObject`.
- **DI Registration:** Register all new services, ViewModels, and Views in `MauiProgram.cs`.
- **XAML:**
  - Always set `x:DataType` for compile-time binding validation.
  - Use MAUI controls only — no Xamarin.Forms APIs.
  - Declare all XML namespaces on the root element.

### Naming Conventions

| Element | Convention | Example |
|---|---|---|
| Class | PascalCase | `AccountsViewModel` |
| Public property | PascalCase | `AccountName` |
| Private field | `_camelCase` | `_databaseService` |
| Method | PascalCase + Async suffix | `LoadAccountsAsync()` |
| Command | MethodName → `{Name}Command` | `LoadAccountsAsync` → `LoadAccountsCommand` |
| XAML resources | PascalCase key | `TypeToSignConverter` |

---

## Branching Strategy

| Branch | Purpose |
|---|---|
| `main` | Stable, release-ready code |
| `develop` | Integration branch for upcoming features |
| `feature/{name}` | New feature development |
| `bugfix/{name}` | Bug fixes |
| `docs-{topic}` | Documentation changes |

### Branch Rules

1. Always branch from `develop` (or `main` for hotfixes).
2. Keep commits focused — one logical change per commit.
3. Write descriptive commit messages (see below).

### Commit Messages

Follow the [Conventional Commits](https://www.conventionalcommits.org/) format:

```
feat: add budget tracking page
fix: correct balance calculation on transaction delete
docs: add user guide and API reference
refactor: extract balance update logic into service method
chore: update CommunityToolkit.Mvvm to 8.5
```

---

## Making Changes

### Adding a New Model

1. Create the class in `Models/` with SQLite attributes.
2. Add `CreateTableAsync<YourModel>()` in `DatabaseService.GetConnectionAsync()`.
3. Add CRUD methods to `DatabaseService`.
4. Document the schema in `docs/database-schema.md`.

### Adding a New Page

1. Create `{Feature}Page.xaml` and `{Feature}Page.xaml.cs` in `Views/`.
2. Create `{Feature}ViewModel.cs` in `ViewModels/`.
3. Register both in `MauiProgram.cs`:
   ```csharp
   builder.Services.AddTransient<FeatureViewModel>();
   builder.Services.AddTransient<FeaturePage>();
   ```
4. Add the route in `AppShell.xaml` (shell content) or `AppShell.xaml.cs` (push route).
5. Set `x:DataType` in the XAML root element.

### Adding a New Service

1. Create `{Name}Service.cs` in `Services/`.
2. Register in `MauiProgram.cs` as `AddSingleton` (shared state) or `AddTransient` (stateless).
3. Inject via constructor in ViewModels that need it.
4. Document public methods in `docs/api-reference.md`.

---

## Pull Request Process

1. **Ensure the build passes:**
   ```bash
   dotnet build MauiApp/MauiApp.csproj
   ```

2. **Self-review your diff** — check for:
   - Unused `using` directives
   - Missing null checks on nullable types
   - Proper DI registration for new types
   - XAML `x:DataType` set correctly

3. **Update documentation** if your change adds or modifies:
   - Models → update `docs/database-schema.md`
   - Service methods → update `docs/api-reference.md`
   - User-facing features → update `docs/user-guide.md`
   - Architecture changes → update `docs/architecture.md`

4. **Open a Pull Request** against `develop` with:
   - A clear title using the conventional commit prefix (e.g., `feat: add budget page`)
   - A description of **what** changed and **why**
   - Screenshots for UI changes

---

## Adding a New Feature (Walkthrough)

Here's an end-to-end example of adding a "Budget" feature:

```
1. Create branch:
   git checkout -b feature/budget-tracking develop

2. Create model:
   Models/Budget.cs

3. Update DatabaseService:
   - Add CreateTableAsync<Budget>() in GetConnectionAsync()
   - Add GetBudgetsAsync(), SaveBudgetAsync(), DeleteBudgetAsync()

4. Create ViewModel:
   ViewModels/BudgetsViewModel.cs
   - Inherit ObservableObject
   - [ObservableProperty] public partial properties
   - [RelayCommand] private async methods

5. Create View:
   Views/BudgetsPage.xaml + BudgetsPage.xaml.cs
   - Set x:DataType="vm:BudgetsViewModel"
   - Inject ViewModel via constructor

6. Register in MauiProgram.cs:
   builder.Services.AddTransient<BudgetsViewModel>();
   builder.Services.AddTransient<BudgetsPage>();

7. Add to Shell (AppShell.xaml):
   <ShellContent Title="Budgets"
                 ContentTemplate="{DataTemplate views:BudgetsPage}"
                 Route="BudgetsPage" />

8. Update documentation:
   - docs/database-schema.md
   - docs/api-reference.md
   - docs/user-guide.md

9. Build, test, commit, push, open PR.
```
