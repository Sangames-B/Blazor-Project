using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

public class UserSessionService
{
    private readonly ProtectedSessionStorage _storage;
    public UserSessionService(ProtectedSessionStorage storage) => _storage = storage;

    public async Task SetUserAsync(string email) =>
        await _storage.SetAsync("userEmail", email);

    public async Task<string> GetUserAsync()
    {
        var result = await _storage.GetAsync<string>("userEmail");
        return result.Success ? result.Value : null;
    }
}