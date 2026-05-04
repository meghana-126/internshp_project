using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;

namespace PlaywrightReqnRollEcommerce.Drivers;

public class BrowserDriver
{
    public IPlaywright? Playwright { get; private set; }
    public IBrowser? Browser { get; private set; }
    public IBrowserContext? Context { get; private set; }
    public IPage? Page { get; private set; }

    public string BaseUrl { get; private set; } = "https://www.saucedemo.com/";

    public async Task InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        BaseUrl = configuration["BaseUrl"] ?? "https://www.saucedemo.com/";

        var headless = bool.Parse(configuration["Headless"] ?? "true");
        var slowMo = int.Parse(configuration["SlowMo"] ?? "0");
        var browserName = configuration["Browser"] ?? "chromium";
        var viewportWidth = int.Parse(configuration["ViewportWidth"] ?? "1366");
        var viewportHeight = int.Parse(configuration["ViewportHeight"] ?? "768");

        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        Browser = browserName.ToLower() switch
        {
            "firefox" => await Playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless,
                SlowMo = slowMo
            }),

            "webkit" => await Playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless,
                SlowMo = slowMo
            }),

            _ => await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless,
                SlowMo = slowMo
            })
        };

        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = viewportWidth,
                Height = viewportHeight
            },
            RecordVideoDir = "Reports/Videos"
        });

        Page = await Context.NewPageAsync();
    }

    public async Task DisposeAsync()
    {
        if (Page != null)
            await Page.CloseAsync();

        if (Context != null)
            await Context.CloseAsync();

        if (Browser != null)
            await Browser.CloseAsync();

        Playwright?.Dispose();
    }
}