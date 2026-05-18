using Microsoft.Playwright;

namespace SampleTest.Components
{
    public class FooterComponent
    {
        private readonly IPage _page;

        public FooterComponent(IPage page)
        {
            _page = page;
        }

        private ILocator Footer =>
            _page.Locator("footer");

        private ILocator ContactLink =>
            _page.GetByRole(AriaRole.Link,
                new() { Name = "Contact" });

        public async Task<bool> IsFooterVisible()
        {
            return await Footer.IsVisibleAsync();
        }

        public async Task OpenContactPage()
        {
            await ContactLink.ClickAsync();
        }
    }
}