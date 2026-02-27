namespace MauiApp.Services;

public class SecureStorageService
{
    private const string UserPinKey = "user_pin";

    public async Task SetUserPinAsync(string pin)
    {
        await SecureStorage.Default.SetAsync(UserPinKey, pin);
    }

    public async Task<string?> GetUserPinAsync()
    {
        return await SecureStorage.Default.GetAsync(UserPinKey);
    }

    public bool RemoveUserPin()
    {
        return SecureStorage.Default.Remove(UserPinKey);
    }

    public async Task<bool> ValidatePinAsync(string enteredPin)
    {
        var storedPin = await GetUserPinAsync();
        return storedPin is not null && storedPin == enteredPin;
    }
}
