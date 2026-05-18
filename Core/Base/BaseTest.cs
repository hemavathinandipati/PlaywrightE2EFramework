using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SampleTest.Utilities;

namespace SampleTest.Core.Base
{
    public class BaseTest : PageTest
    {
        protected string BaseUrl;

        [SetUp]
        public void Setup()
        {
            BaseUrl = ConfigReader.BaseUrl;

            TestContext.Progress.WriteLine($"BaseUrl = {BaseUrl}");
        }

        [TearDown]
        public async Task TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status ==
                NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var fileName =
                    $"screenshot_{TestContext.CurrentContext.Test.Name}.png";

                await Page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = fileName,
                    FullPage = true
                });

                TestContext.AddTestAttachment(fileName);
            }
        }
    }
}