using AventStack.ExtentReports;
using AventStack.ExtentReports.MarkupUtils;
using AventStack.ExtentReports.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using log4net;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.helpers

{

internal class ScreenshotHelper 
{

    public static async Task<byte[]> CaptureScreenshot(string projectRoot, IPage page)
{
    var screenshotDir = Path.Combine(projectRoot, "screenshots");
    Directory.CreateDirectory(screenshotDir);

    return await page.ScreenshotAsync(new PageScreenshotOptions
    {
        Path = Path.Combine(screenshotDir, $"{SafeFileName(TestContext.CurrentContext.Test.Name)}.png"),
        FullPage = true
    });
}

    /// <summary>
    /// Имя параметризованного теста содержит кавычки, двоеточия и т.п. (CheckSearch("bmw")).
    /// Такие символы недопустимы в Windows и в артефактах GitHub Actions — заменяем их на '_'.
    /// </summary>
    private static string SafeFileName(string name) =>
        Regex.Replace(name, @"[""':<>|*?\\/\r\n]", "_");
}}