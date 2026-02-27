# User Guide

Welcome to the **Advanced Personal Finance & Wealth Tracker**! This guide walks you through every feature of the app.

---

## Table of Contents

1. [Getting Started](#1-getting-started)
2. [Managing Accounts](#2-managing-accounts)
   - [Creating an Account](#21-creating-an-account)
   - [Viewing Your Accounts](#22-viewing-your-accounts)
   - [Deleting an Account](#23-deleting-an-account)
3. [Managing Transactions](#3-managing-transactions)
   - [Opening an Account's Transactions](#31-opening-an-accounts-transactions)
   - [Adding a Transaction](#32-adding-a-transaction)
   - [Understanding Transaction Types](#33-understanding-transaction-types)
   - [Deleting a Transaction](#34-deleting-a-transaction)
4. [Pull-to-Refresh](#4-pull-to-refresh)
5. [Data Privacy & Security](#5-data-privacy--security)
6. [Frequently Asked Questions](#6-frequently-asked-questions)

---

## 1. Getting Started

When you launch the app for the first time, you'll see the **Accounts** screen. This is the home screen of the app. It will be empty until you create your first account.

The app stores all your data locally on your device. No internet connection is required, and no data is sent to any server.

---

## 2. Managing Accounts

Accounts represent your real-world financial accounts. You can create accounts for:

| Type | Example Use |
|---|---|
| **Checking** | Everyday bank account |
| **Savings** | Savings or high-yield account |
| **Credit** | Credit card |
| **Investment** | Brokerage, retirement (401k, IRA) |
| **Cash** | Physical cash / wallet |

### 2.1 Creating an Account

1. On the **Accounts** screen, you'll see the **"Add New Account"** form at the top.
2. Enter a name for your account (e.g., "Chase Checking", "Emergency Fund").
3. Select the account type from the dropdown picker.
4. Tap **"Create Account"**.

The new account appears in the list below with a `$0.00` balance. The balance will update automatically as you add transactions.

### 2.2 Viewing Your Accounts

Each account card displays:

```
┌─────────────────────────────────────┐
│  Chase Checking            $2,450.00│
│  Checking                       USD │
└─────────────────────────────────────┘
```

- **Top-left:** Account name
- **Top-right:** Current balance (formatted as currency)
- **Bottom-left:** Account type
- **Bottom-right:** Currency code

Tap any account card to view its transactions.

### 2.3 Deleting an Account

> ⚠️ **Warning:** Deleting an account permanently removes the account **and all of its transactions**. This action cannot be undone.

1. Find the account you want to delete.
2. **Swipe the account card to the left** to reveal the red **"Delete"** button.
3. Tap **"Delete"**.

---

## 3. Managing Transactions

Transactions track every income, expense, and transfer within an account.

### 3.1 Opening an Account's Transactions

1. On the **Accounts** screen, **tap an account card**.
2. You'll be navigated to the **Transactions** screen for that account.
3. The page title shows the account name (e.g., "Transactions – Chase Checking").

### 3.2 Adding a Transaction

1. On the **Transactions** screen, fill out the form at the top:

   | Field | What to enter |
   |---|---|
   | **Amount** | The monetary value (always enter a positive number) |
   | **Type** | Income, Expense, or Transfer |
   | **Category** | A label like "Salary", "Food", "Rent", "Utilities" |
   | **Description** | Optional memo (e.g., "Weekly groceries at Costco") |
   | **Date** | The date the transaction occurred |

2. Tap **"Add Transaction"**.

The transaction appears in the list and the parent account's balance updates automatically:
- **Income** transactions **add** to the balance.
- **Expense** transactions **subtract** from the balance.
- **Transfer** transactions **subtract** from the balance (the receiving side would be a separate Income on another account).

### 3.3 Understanding Transaction Types

| Type | Balance Effect | When to use |
|---|---|---|
| **Income** | +Amount | Salary, freelance payment, refund, interest earned |
| **Expense** | −Amount | Rent, groceries, subscriptions, bills |
| **Transfer** | −Amount | Money moved to another account (record Income on the other side) |

### 3.4 Deleting a Transaction

> ⚠️ **Note:** Deleting a transaction automatically reverses its impact on the account balance.

1. Find the transaction in the list.
2. **Swipe the transaction card to the left** to reveal the red **"Delete"** button.
3. Tap **"Delete"**.

The account balance updates to reflect the removal.

---

## 4. Pull-to-Refresh

Both the **Accounts** and **Transactions** lists support pull-to-refresh:

1. **Pull down** (swipe from top) on the list area.
2. A loading spinner appears briefly.
3. The list reloads with the latest data from the database.

This is useful if data might have changed (e.g., after a background operation or for debugging).

---

## 5. Data Privacy & Security

### Where is my data stored?

All financial data is stored in a **local SQLite database** on your device:

| Platform | Location |
|---|---|
| Android | `/data/data/com.companyname.mauiapp/files/finance_tracker.db3` |
| iOS | `Library/` directory (sandboxed) |
| macOS | `~/Library/Containers/.../Data/Library/` (sandboxed) |
| Windows | `%LOCALAPPDATA%\Packages\...\LocalState\finance_tracker.db3` |

This location is inside your app's **private sandbox** — no other app can read or modify it.

### Is my data encrypted?

- The **SQLite database** is not encrypted at the file level. It relies on the platform's app sandbox for protection. If you need database-level encryption, consider integrating [SQLCipher](https://www.zetetic.net/sqlcipher/).
- The **User PIN** (if configured) is stored via the platform's **secure storage** (Android KeyStore, iOS Keychain, Windows DPAPI), which encrypts the value at rest.

### What happens if I uninstall the app?

All data is deleted when you uninstall the app. Consider exporting or backing up your data before uninstalling. (Export functionality can be added in a future version.)

### Does the app connect to the internet?

**No.** The app is 100% offline. No data is transmitted, no analytics are collected, and no accounts need to be created on any server.

---

## 6. Frequently Asked Questions

### Q: Can I track multiple currencies?

Each account has a `Currency` field (defaults to USD). Currently, the currency is stored as metadata — the app does not perform currency conversion. You can create separate accounts for different currencies (e.g., "EUR Savings", "GBP Checking").

### Q: How do I record a transfer between two accounts?

Record two transactions:
1. An **Expense** (or **Transfer**) on the source account.
2. An **Income** on the destination account.

Both should have the same amount and can share a description like "Transfer to Savings".

### Q: Can I edit a transaction after creating it?

The current version does not include an edit screen. To correct a transaction:
1. Delete the incorrect transaction (swipe-to-delete).
2. Re-enter the correct transaction.

### Q: Is there a budget or reporting feature?

Not yet. The current version focuses on account management and transaction recording. Budget tracking, charts, and reports are planned for future releases.

### Q: What if I forget my PIN?

Use the `SecureStorageService.RemoveUserPin()` method programmatically, or clear the app's data from your device settings. This will remove the PIN but will **not** delete your financial data.

### Q: Can I export my data?

Not in the current version. A CSV/PDF export feature is planned for a future release. In the meantime, advanced users can copy the `finance_tracker.db3` file from the app data directory and open it with any SQLite browser (e.g., [DB Browser for SQLite](https://sqlitebrowser.org/)).
