// common-test/Playwright/PlaywrightFixture.cs
using Microsoft.Playwright;
using NUnit.Framework;
using TestProject1.tests.common_test.Config;

[SetUpFixture] // run one time for assembly
public class PlaywrightFixture
{
    public static IPlaywright PW = default!;
    public static IBrowser Browser = default!;
    public static TestSettings Settings = default!;

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        Settings = TestSettingsLoader.Load();
        PW = await Playwright.CreateAsync();

        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = Settings.Headless
        };

        Browser = Settings.Browser.ToLower() switch
        {
            "firefox" => await PW.Firefox.LaunchAsync(launchOptions),
            "webkit" => await PW.Webkit.LaunchAsync(launchOptions),
            _ => await PW.Chromium.LaunchAsync(launchOptions)
        };
    }

    [OneTimeTearDown]
    public async Task GlobalTeardown()
    {
        await Browser?.CloseAsync()!;
        PW?.Dispose();
    }
}
