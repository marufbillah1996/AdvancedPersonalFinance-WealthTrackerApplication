# API Reference

This document lists every public service method and ViewModel command available in the application.

---

## DatabaseService

**Namespace:** `MauiApp.Services`
**Lifetime:** Singleton
**Database path:** `FileSystem.AppDataDirectory/finance_tracker.db3`

### Account Operations

| Method | Signature | Description |
|---|---|---|
| `GetAccountsAsync` | `Task<List<Account>> GetAccountsAsync()` | Returns all accounts. |
| `GetAccountAsync` | `Task<Account?> GetAccountAsync(int id)` | Returns a single account by ID, or `null`. |
| `SaveAccountAsync` | `Task<int> SaveAccountAsync(Account account)` | Inserts (if `Id == 0`) or updates an account. Returns rows affected. |
| `DeleteAccountAsync` | `Task<int> DeleteAccountAsync(Account account)` | Deletes the account **and all its child transactions**. Returns rows affected. |
| `GetAccountWithTransactionsAsync` | `Task<Account?> GetAccountWithTransactionsAsync(int accountId)` | Returns the account with its `Transactions` navigation property populated. |

### Transaction Operations

| Method | Signature | Description |
|---|---|---|
| `GetTransactionsAsync` | `Task<List<Transaction>> GetTransactionsAsync()` | Returns all transactions, ordered by `Date` descending. |
| `GetTransactionsByAccountAsync` | `Task<List<Transaction>> GetTransactionsByAccountAsync(int accountId)` | Returns transactions for a specific account, ordered by `Date` descending. |
| `GetTransactionAsync` | `Task<Transaction?> GetTransactionAsync(int id)` | Returns a single transaction by ID, or `null`. |
| `SaveTransactionAsync` | `Task<int> SaveTransactionAsync(Transaction transaction)` | Inserts (if `Id == 0`) or updates a transaction. Returns rows affected. |
| `DeleteTransactionAsync` | `Task<int> DeleteTransactionAsync(Transaction transaction)` | Deletes a single transaction. Returns rows affected. |

### Usage Example

```csharp
// Inject via constructor
public class MyViewModel(DatabaseService db)
{
    public async Task Example()
    {
        // Create an account
        var account = new Account { Name = "Main Checking", AccountType = "Checking" };
        await db.SaveAccountAsync(account);

        // Add a transaction
        var transaction = new Transaction
        {
            AccountId = account.Id,
            Amount = 1500.00m,
            Type = "Income",
            Category = "Salary",
            Date = DateTime.Today
        };
        await db.SaveTransactionAsync(transaction);

        // Query
        var allAccounts = await db.GetAccountsAsync();
        var withTx = await db.GetAccountWithTransactionsAsync(account.Id);
    }
}
```

---

## SecureStorageService

**Namespace:** `MauiApp.Services`
**Lifetime:** Singleton
**Storage key:** `"user_pin"`

| Method | Signature | Description |
|---|---|---|
| `SetUserPinAsync` | `Task SetUserPinAsync(string pin)` | Stores the PIN in the platform's secure vault. |
| `GetUserPinAsync` | `Task<string?> GetUserPinAsync()` | Retrieves the stored PIN, or `null` if none set. |
| `RemoveUserPin` | `bool RemoveUserPin()` | Removes the stored PIN. Returns `true` if it existed. |
| `ValidatePinAsync` | `Task<bool> ValidatePinAsync(string enteredPin)` | Compares `enteredPin` against the stored PIN. Returns `false` if no PIN is set. |

### Platform Backends

| Platform | Secure Storage Backend |
|---|---|
| Android | EncryptedSharedPreferences (Android KeyStore) |
| iOS / macOS | Keychain Services |
| Windows | Data Protection API (DPAPI) |

### Usage Example

```csharp
public class MyViewModel(SecureStorageService secure)
{
    public async Task SetupPin()
    {
        await secure.SetUserPinAsync("1234");
    }

    public async Task<bool> Login(string pin)
    {
        return await secure.ValidatePinAsync(pin);
    }
}
```

---

## AccountsViewModel

**Namespace:** `MauiApp.ViewModels`
**Base class:** `ObservableObject` (CommunityToolkit.Mvvm)
**Lifetime:** Transient

### Observable Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsBusy` | `bool` | `false` | True while data is loading (drives `RefreshView`). |
| `NewAccountName` | `string` | `""` | Bound to the "Account name" entry. |
| `NewAccountType` | `string` | `"Checking"` | Bound to the account type picker. |

### Collections

| Property | Type | Description |
|---|---|---|
| `Accounts` | `ObservableCollection<Account>` | Displayed in the accounts `CollectionView`. |

### Commands

| Command | Generated from | Behavior |
|---|---|---|
| `LoadAccountsCommand` | `LoadAccountsAsync()` | Clears and reloads `Accounts` from SQLite. Skips if `IsBusy`. |
| `AddAccountCommand` | `AddAccountAsync()` | Validates `NewAccountName`, creates the account, resets form, reloads list. |
| `DeleteAccountCommand` | `DeleteAccountAsync(Account)` | Deletes the account and its transactions, then reloads list. |

---

## TransactionsViewModel

**Namespace:** `MauiApp.ViewModels`
**Base class:** `ObservableObject` (CommunityToolkit.Mvvm)
**Implements:** `IQueryAttributable`
**Lifetime:** Transient

### Observable Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsBusy` | `bool` | `false` | True while data is loading. |
| `AccountId` | `int` | `0` | Parent account ID (set via query parameter). |
| `AccountName` | `string` | `""` | Parent account name (set via query parameter). |
| `NewAmount` | `decimal` | `0` | Bound to the amount entry. |
| `NewType` | `string` | `"Expense"` | Bound to the type picker (Income / Expense / Transfer). |
| `NewCategory` | `string` | `""` | Bound to the category entry. |
| `NewDescription` | `string` | `""` | Bound to the description entry. |
| `NewDate` | `DateTime` | `DateTime.Today` | Bound to the date picker. |

### Collections

| Property | Type | Description |
|---|---|---|
| `Transactions` | `ObservableCollection<Transaction>` | Displayed in the transactions `CollectionView`. |

### Commands

| Command | Generated from | Behavior |
|---|---|---|
| `LoadTransactionsCommand` | `LoadTransactionsAsync()` | Loads transactions for `AccountId`. Skips if `IsBusy`. |
| `AddTransactionCommand` | `AddTransactionAsync()` | Validates input, saves the transaction, updates account balance, resets form, reloads list. |
| `DeleteTransactionCommand` | `DeleteTransactionAsync(Transaction)` | Reverses the balance impact, deletes the transaction, reloads list. |

### Query Parameters

Received when navigating from `AccountsPage`:

| Parameter | Type | Maps to |
|---|---|---|
| `AccountId` | `int` | `AccountId` property |
| `AccountName` | `string` | `AccountName` property |

---

## TypeToSignConverter

**Namespace:** `MauiApp.Converters`
**Implements:** `IValueConverter`
**XAML Key:** `TypeToSignConverter` (registered in `App.xaml`)

| Input (`value`) | Output |
|---|---|
| `"Income"` | `"+"` |
| Any other string | `"-"` |

Used in the `TransactionsPage` item template to prefix amounts with `+` or `-`.
