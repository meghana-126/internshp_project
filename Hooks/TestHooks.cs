using NUnit.Framework;
using PlaywrightReqnRollEcommerce.Drivers;
using Reqnroll;

namespace PlaywrightReqnRollEcommerce.Hooks;

[Binding]
public class TestHooks
{
    private readonly BrowserDriver _browserDriver;
    private readonly ScenarioContext _scenarioContext;

    public TestHooks(BrowserDriver browserDriver, ScenarioContext scenarioContext)
    {
        _browserDriver = browserDriver;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        Directory.CreateDirectory("Reports");
        Directory.CreateDirectory("Reports/Screenshots");
        Directory.CreateDirectory("Reports/Videos");

        await _browserDriver.InitializeAsync();
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        if (_scenarioContext.TestError != null && _browserDriver.Page != null)
        {
            var scenarioName = _scenarioContext.ScenarioInfo.Title
                .Replace(" ", "_")
                .Replace(":", "")
                .Replace("/", "_")
                .Replace("\\", "_");

            var screenshotPath = Path.Combine(
                "Reports",
                "Screenshots",
                $"{scenarioName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            );

            await _browserDriver.Page.ScreenshotAsync(new()
            {
                Path = screenshotPath,
                FullPage = true
            });

            TestContext.AddTestAttachment(screenshotPath);
        }

        await _browserDriver.DisposeAsync();
    }
}