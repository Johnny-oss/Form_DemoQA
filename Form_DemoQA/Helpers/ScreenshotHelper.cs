using OpenQA.Selenium;
using System;
using System.IO;

namespace Form_DemoQA.Helpers
{
    public static class ScreenshotHelper
    {
        public static void TakeScreenshot(IWebDriver driver, string fileName)
        {
            string projectPath = Directory.GetParent(
                AppDomain.CurrentDomain.BaseDirectory
            )!.Parent!.Parent!.Parent!.FullName;

            string folder = Path.Combine(projectPath, "Screenshots");
            Directory.CreateDirectory(folder);

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(Path.Combine(folder, fileName));
        }
    }
}