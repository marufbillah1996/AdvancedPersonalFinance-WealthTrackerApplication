# Database Schema

All data is stored in a single SQLite database file at:

```
{FileSystem.AppDataDirectory}/finance_tracker.db3
```

This path resolves to the platform's private app data directory — inaccessible to other apps without root/jailbreak.

---

## Entity-Relationship Diagram

```
┌──────────────────────┐          ┌──────────────────────────────┐
│       Account         │          │        Transaction            │
├──────────────────────┤          ├──────────────────────────────┤
│ PK  Id          INT   │ ◄──┐    │ PK  Id            INT         │
│     Name        TEXT  │    │    │ FK  AccountId     INT (Indexed)│───┐
│     AccountType TEXT  │    │    │     Amount        DECIMAL      │   │
│     Currency    TEXT  │    └────│     Type          TEXT         │   │
│     Balance     DEC   │         │     Category      TEXT         │   │
│     Note        TEXT? │         │     Description   TEXT?        │   │
│     CreatedAt   DATE  │         │     Date          DATETIME     │   │
└──────────────────────┘          │     CreatedAt     DATETIME     │   │
                                  └──────────────────────────────┘   │
                                           │                         │
                                           └─── One-to-Many ────────┘
                                       (One Account has many Transactions)
```

---

## Table: `Account`

| Column | C# Type | SQLite Type | Attributes | Default | Description |
|---|---|---|---|---|---|
| `Id` | `int` | `INTEGER` | `[PrimaryKey, AutoIncrement]` | Auto | Unique identifier |
| `Name` | `string` | `TEXT` | `[MaxLength(100), NotNull]` | `""` | Display name (e.g. "My Checking") |
| `AccountType` | `string` | `TEXT` | `[MaxLength(50)]` | `""` | One of: Checking, Savings, Credit, Investment, Cash |
| `Currency` | `string` | `TEXT` | `[MaxLength(10)]` | `"USD"` | ISO 4217 currency code |
| `Balance` | `decimal` | `REAL` | — | `0` | Current computed balance |
| `Note` | `string?` | `TEXT` | `[MaxLength(250)]` | `null` | Optional user note |
| `CreatedAt` | `DateTime` | `TEXT` | — | `DateTime.UtcNow` | Record creation timestamp |

### Navigation Property (Not Stored)

| Property | Attribute | Description |
|---|---|---|
| `Transactions` | `[Ignore]` | In-memory list populated by `GetAccountWithTransactionsAsync()`. Not persisted to SQLite. |

### Source

```csharp
// Models/Account.cs
public class Account
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100), NotNull]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AccountType { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    public decimal Balance { get; set; }

    [MaxLength(250)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public List<Transaction> Transactions { get; set; } = [];
}
```

---

## Table: `Transaction`

| Column | C# Type | SQLite Type | Attributes | Default | Description |
|---|---|---|---|---|---|
| `Id` | `int` | `INTEGER` | `[PrimaryKey, AutoIncrement]` | Auto | Unique identifier |
| `AccountId` | `int` | `INTEGER` | `[Indexed, NotNull]` | — | Foreign key → `Account.Id` |
| `Amount` | `decimal` | `REAL` | `[NotNull]` | `0` | Monetary amount (always positive) |
| `Type` | `string` | `TEXT` | `[MaxLength(50), NotNull]` | `""` | One of: Income, Expense, Transfer |
| `Category` | `string` | `TEXT` | `[MaxLength(100)]` | `""` | User-defined category (e.g. Food, Salary) |
| `Description` | `string?` | `TEXT` | `[MaxLength(250)]` | `null` | Optional memo |
| `Date` | `DateTime` | `TEXT` | — | `DateTime.UtcNow` | When the transaction occurred |
| `CreatedAt` | `DateTime` | `TEXT` | — | `DateTime.UtcNow` | Record creation timestamp |

### Source

```csharp
// Models/Transaction.cs
public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int AccountId { get; set; }

    [NotNull]
    public decimal Amount { get; set; }

    [MaxLength(50), NotNull]
    public string Type { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

---

## Relationship: Account → Transaction (One-to-Many)

- Each `Transaction` references its parent `Account` through `AccountId`.
- The `[Indexed]` attribute on `AccountId` creates a database index for fast lookups.
- sqlite-net-pcl does not enforce foreign keys at the database level. The relationship is maintained in application code:
  - **On account delete:** `DatabaseService.DeleteAccountAsync()` first deletes all child transactions (`WHERE AccountId = ?`), then deletes the account.
  - **On transaction add:** `TransactionsViewModel.AddTransactionAsync()` updates the parent account's `Balance`.
  - **On transaction delete:** `TransactionsViewModel.DeleteTransactionAsync()` reverses the balance change.

---

## Database Initialization

The database is initialized lazily on first access in `DatabaseService.GetConnectionAsync()`:

```csharp
_database = new SQLiteAsyncConnection(_dbPath,
    SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

await _database.CreateTableAsync<Account>();
await _database.CreateTableAsync<Transaction>();
```

`CreateTableAsync` is idempotent — it creates the table only if it does not already exist. Existing data is preserved across app updates.
