using Microsoft.Playwright;
using SampleTest.Components;

namespace SampleTest.Core.Base
{
    public class BasePage
    {
        protected IPage Page;

        public BasePage(IPage page)
        {
            Page = page;
        }

        public HeaderComponent Header =>
            new HeaderComponent(Page);

        protected async Task ClickAsync(ILocator locator)
        {
            await locator.ClickAsync();
        }

        protected async Task FillAsync(
            ILocator locator,
            string text)
        {
            await locator.FillAsync(text);
        }

        protected async Task<string> GetTextAsync(
            ILocator locator)
        {
            return await locator.InnerTextAsync();
        }

        protected async Task WaitForElementAsync(
            ILocator locator)
        {
            await locator.WaitForAsync();
        }
    }
}