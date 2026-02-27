using MauiApp.Models;
using SQLite;

namespace MauiApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "finance_tracker.db3");
    }

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        _database = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _database.CreateTableAsync<Account>();
        await _database.CreateTableAsync<Transaction>();

        return _database;
    }

    // ──────────────────────────── Account CRUD ────────────────────────────

    public async Task<List<Account>> GetAccountsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Account>().ToListAsync();
    }

    public async Task<Account?> GetAccountAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Account>().FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<int> SaveAccountAsync(Account account)
    {
        var db = await GetConnectionAsync();
        if (account.Id != 0)
            return await db.UpdateAsync(account);

        return await db.InsertAsync(account);
    }

    public async Task<int> DeleteAccountAsync(Account account)
    {
        var db = await GetConnectionAsync();
        // Delete child transactions first
        await db.Table<Transaction>().DeleteAsync(t => t.AccountId == account.Id);
        return await db.DeleteAsync(account);
    }

    // ──────────────────────────── Transaction CRUD ────────────────────────────

    public async Task<List<Transaction>> GetTransactionsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Transaction>().OrderByDescending(t => t.Date).ToListAsync();
    }

    public async Task<List<Transaction>> GetTransactionsByAccountAsync(int accountId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Transaction>()
                       .Where(t => t.AccountId == accountId)
                       .OrderByDescending(t => t.Date)
                       .ToListAsync();
    }

    public async Task<Transaction?> GetTransactionAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Transaction>().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<int> SaveTransactionAsync(Transaction transaction)
    {
        var db = await GetConnectionAsync();
        if (transaction.Id != 0)
            return await db.UpdateAsync(transaction);

        return await db.InsertAsync(transaction);
    }

    public async Task<int> DeleteTransactionAsync(Transaction transaction)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(transaction);
    }

    // ──────────────────────────── Aggregation helpers ────────────────────────────

    public async Task<Account?> GetAccountWithTransactionsAsync(int accountId)
    {
        var account = await GetAccountAsync(accountId);
        if (account is null)
            return null;

        account.Transactions = await GetTransactionsByAccountAsync(accountId);
        return account;
    }
}
