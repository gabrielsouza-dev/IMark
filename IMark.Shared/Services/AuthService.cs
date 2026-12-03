using IMark.Shared.Interfaces;
using IMark.Shared.Models.DTO.DemoLogins;
using IMark.Shared.Models.Enums;
using IMark.Shared.Models.Requests;
using System.Net;
using System.Net.Http.Json;

namespace IMark.Shared.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ITokenStorage _tokenStorage;

    public AuthService(HttpClient http, ITokenStorage tokenStorage)
    {
        _http = http;
        _tokenStorage = tokenStorage;
    }

    public async Task<LoginStatus> LoginAsync(LoginRequest loginRequest)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", loginRequest);
        if (response.StatusCode == HttpStatusCode.Forbidden) return LoginStatus.AccessDenied;
        if (!response.IsSuccessStatusCode) return LoginStatus.InvalidCredentials;

        var result = await response.Content.ReadFromJsonAsync<LoginResult>();
        if (result?.Token == null) return LoginStatus.InvalidCredentials;

        await _tokenStorage.SaveTokenAsync(result.Token);
        return LoginStatus.Success;
    }

    public async Task<DemoLoginsDTO?> GetDemoLoginsAsync()
        => await _http.GetFromJsonAsync<DemoLoginsDTO>("api/demo-logins");

    public async Task LogoutAsync() => await _tokenStorage.RemoveTokenAsync();
}

public class LoginResult
{
    public string Token { get; set; } = string.Empty;
}