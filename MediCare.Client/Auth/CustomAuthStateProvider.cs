using Blazored.LocalStorage;
using MediCare.Application.Dtos;
using MediCare.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MediCare.Client.Auth;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ILocalStorageService _localStorage;
    private readonly ApiService _apiService;
    private ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

    public CustomAuthStateProvider(ILocalStorageService localStorage, ApiService apiService)
    {
        _localStorage = localStorage;
        _apiService = apiService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            
            if (string.IsNullOrEmpty(token))
            {
                return new AuthenticationState(_anonymous);
            }

            // Validate token and check if expired
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            
            if (jwtToken.ValidTo < DateTime.UtcNow)
            {
                // Try to refresh token
                var refreshToken = await _localStorage.GetItemAsync<string>("refreshToken");
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    var refreshResult = await _apiService.RefreshTokenAsync(new RefreshTokenRequest 
                    { 
                        Token = token, 
                        RefreshToken = refreshToken 
                    });

                    if (refreshResult?.Succeeded == true && !string.IsNullOrEmpty(refreshResult.Token))
                    {
                        await _localStorage.SetItemAsync("authToken", refreshResult.Token);
                        await _localStorage.SetItemAsync("refreshToken", refreshResult.RefreshToken);
                        token = refreshResult.Token;
                    }
                    else
                    {
                        await ClearAuthDataAsync();
                        return new AuthenticationState(_anonymous);
                    }
                }
                else
                {
                    await ClearAuthDataAsync();
                    return new AuthenticationState(_anonymous);
                }
            }

            _apiService.SetAuthorizationToken(token);
            var identity = GetClaimsIdentityFromToken(token);
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch
        {
            return new AuthenticationState(_anonymous);
        }
    }

    public async Task MarkUserAsAuthenticated(LoginResponse response)
    {
        await _localStorage.SetItemAsync("authToken", response.Token);
        await _localStorage.SetItemAsync("refreshToken", response.RefreshToken);
        await _localStorage.SetItemAsync("user", response.User);

        _apiService.SetAuthorizationToken(response.Token!);

        var identity = GetClaimsIdentityFromToken(response.Token!);
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOut()
    {
        await ClearAuthDataAsync();
        _apiService.ClearAuthorizationToken();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
    }

    private async Task ClearAuthDataAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("refreshToken");
        await _localStorage.RemoveItemAsync("user");
    }

    private ClaimsIdentity GetClaimsIdentityFromToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        
        var claims = jwtToken.Claims.ToList();
        
        return new ClaimsIdentity(claims, "jwt");
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        return await _localStorage.GetItemAsync<UserDto>("user");
    }

    public async Task<bool> IsInRoleAsync(string role)
    {
        var authState = await GetAuthenticationStateAsync();
        return authState.User.IsInRole(role);
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var authState = await GetAuthenticationStateAsync();
        return authState.User.Identity?.IsAuthenticated ?? false;
    }
}
