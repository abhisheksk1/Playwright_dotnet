using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class LoginPage(IPage page)
{
    private IPage _page = page;
    private ILocator _lnkLogin => _page.Locator("text=Login");
    private ILocator _username => _page.Locator("#UserName");
    private ILocator _password => _page.Locator("#Password");
    private ILocator _btnLogin => _page.Locator("#loginIn");
    private ILocator _helloAdmin => _page.Locator("text=Hello admin!");

    public async Task ClickLogin() => await _lnkLogin.ClickAsync();

    public async Task Login(string username, string password)
    {
        await _username.FillAsync(username);
        await _password.FillAsync(password);
        await _btnLogin.ClickAsync();
    }

    public async Task VerifyLogin()
    {
        var _helloAdminExist = await _helloAdmin.IsVisibleAsync();
        Assert.That(
            _helloAdminExist,
            Is.True,
            "Expected 'Hello admin!' text to be visible after login"
        );

    }
}