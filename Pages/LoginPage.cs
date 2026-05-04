using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace PlaywrightReqnRollEcommerce.Pages;

public class LoginPage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    private const string UsernameInput = "#user-name";
    private const string PasswordInput = "#password";
    private const string LoginButton = "#login-button";
    private const string ErrorMessage = "[data-test='error']";

    public LoginPage(IPage page, string baseUrl)
    {
        _page = page;
        _baseUrl = baseUrl;
    }

    public async Task OpenAsync()
    {
        await _page.GotoAsync(_baseUrl);
    }

    public async Task LoginAsync(string username, string password)
    {
        await _page.FillAsync(UsernameInput, username);
        await _page.FillAsync(PasswordInput, password);
        await _page.ClickAsync(LoginButton);
    }

    public async Task ClickLoginWithoutCredentialsAsync()
    {
        await _page.ClickAsync(LoginButton);
    }

    public async Task VerifyLoginErrorDisplayedAsync()
    {
        await Assertions.Expect(_page.Locator(ErrorMessage)).ToBeVisibleAsync();
    }

    public async Task VerifyUserIsOnLoginPageAsync()
    {
        await Assertions.Expect(_page).ToHaveURLAsync(new Regex(".*saucedemo.com.*"));
        await Assertions.Expect(_page.Locator(LoginButton)).ToBeVisibleAsync();
    }
}