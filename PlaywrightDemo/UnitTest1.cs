using Microsoft.Playwright;
using PlaywrightDemo.Pages;


namespace PlaywrightDemo;

public class Tests
{
    [SetUp]
    public void Setup()
    {

    }

    [Test]
    public async Task Test1()    // to make the Test1() func async I added "async Task" instead of void
    {
        //Playwright
        using var playwright = await Playwright.CreateAsync();
        // Browser
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });
        //Page
        var page = await browser.NewPageAsync();

        //Go to the URL
        await page.GotoAsync("http://www.eaapp.somee.com");

        //Click on Login
        await page.ClickAsync("text=Login");

        //Take Screenshot
        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = "EAAPP.jpg"
        });

        //Login Operation
        await page.FillAsync("#UserName", "admin");
        await page.FillAsync("#Password", "password");
        await page.ClickAsync("#loginIn");
        var isExist = await page.Locator("text='Hello admin!'").IsVisibleAsync();

        Assert.That(
            isExist,
            Is.True,
            "Expected 'Hello admin!' text to be visible after login"
        );


    }

    [Test]
    public async Task Test1withPOM()    // to make the Test1() func async I added "async Task" instead of void
    {
        //Playwright
        using var playwright = await Playwright.CreateAsync();
        // Browser
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });
        //Page
        var page = await browser.NewPageAsync();

        //Go to the URL
        await page.GotoAsync("http://www.eaapp.somee.com");

        LoginPage loginPage = new LoginPage(page);

        await loginPage.ClickLogin();
        await loginPage.Login("admin", "password");
        await loginPage.VerifyLogin();


    }
}
