using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ExpenseTracker.Tests;

public class LoginIntegrationTests(ExpenseTrackerWebFactory factory)
    : IClassFixture<ExpenseTrackerWebFactory>
{
    [Fact]
    public async Task Successful_login_creates_cookie_and_redirects_to_user_dashboard()
    {
        using var client = CreateClient();
        var response = await PostLoginAsync(client, "webuser@example.com", "User@123");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Dashboard", response.Headers.Location?.OriginalString);
        Assert.Contains(response.Headers, x => x.Key.Equals("Set-Cookie", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Invalid_login_shows_generic_message()
    {
        using var client = CreateClient();
        var response = await PostLoginAsync(client, "webuser@example.com", "incorrect");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Invalid email or password.", html);
    }

    [Fact]
    public async Task Inactive_login_uses_same_generic_message()
    {
        using var client = CreateClient();
        var response = await PostLoginAsync(client, "inactive@example.com", "User@123");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Invalid email or password.", html);
    }

    [Fact]
    public async Task Normal_user_is_redirected_from_admin_area()
    {
        using var client = CreateClient();
        var login = await PostLoginAsync(client, "webuser@example.com", "User@123");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var response = await client.GetAsync("/AdminUsers");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/AccessDenied", response.Headers.Location?.AbsolutePath);
    }

    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
        BaseAddress = new Uri("https://localhost")
    });

    private static async Task<HttpResponseMessage> PostLoginAsync(
        HttpClient client, string email, string password)
    {
        var page = await client.GetAsync("/Account/Login");
        var html = await page.Content.ReadAsStringAsync();
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);
        Assert.True(match.Success, "The login page did not contain an antiforgery token.");

        return await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["RememberMe"] = "false",
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(match.Groups[1].Value)
        }));
    }
}
