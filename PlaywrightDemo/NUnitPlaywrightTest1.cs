// using Microsoft.Playwright;
// using Microsoft.Playwright.NUnit;


// namespace PlaywrightDemo;

// public class NUnitPlaywrightTest1 : PageTest
// {
//     [SetUp]
//     public async Task Setup()
//     {
//         //Go to the URL
//         await Page.GotoAsync("http://www.eaapp.somee.com");

//     }

//     [Test]
//     public async Task Test1()    // to make the Test1() func async I added "async Task" instead of void
//     {
        
//         //Click on Login
//         await Page.ClickAsync("text=Login");

//         //Take Screenshot
//         await Page.ScreenshotAsync(new PageScreenshotOptions
//         {
//             Path = "EAAPP.jpg"
//         });

//         //Login Operation
//         await Page.FillAsync("#UserName", "admin");
//         await Page.FillAsync("#Password", "password");
//         await Page.ClickAsync("#loginIn");

//         await Expect(Page.Locator("text='Hello admin!'")).ToBeVisibleAsync();


//     }
// }
