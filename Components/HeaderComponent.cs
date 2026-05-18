using Microsoft.Playwright;

namespace SampleTest.Components
{
    public class HeaderComponent
    {
        private readonly IPage _page;

        public HeaderComponent(IPage page)
        {
            _page = page;
        }

        // 🔹 Existing locators (unchanged)
        private ILocator CartButton =>
            _page.GetByRole(AriaRole.Link, new() { Name = "Cart" });

        private ILocator SignInLink =>
            _page.GetByRole(AriaRole.Link, new() { Name = "Sign in" });

        // 🔥 FIXED: Use stable data-test instead of placeholder
        private ILocator SearchInput =>
            _page.Locator("[data-test=search-query]");

        // 🔥 NEW: Add search button locator (handles duplicate buttons)
        private ILocator SearchButton =>
            _page.Locator("[data-test=search-submit]").First;

        // 🔹 Actions
        public async Task SearchAsync(string product)
        {
            await SearchInput.FillAsync(product);

            // Using button click instead of Enter (more reliable across environments)
            await SearchButton.ClickAsync();
        }

        public async Task<bool> IsSearchBarVisibleAsync()
        {
            return await SearchInput.IsVisibleAsync();
        }

        public async Task OpenCartAsync()
        {
            await CartButton.ClickAsync();
        }

        public async Task OpenLoginAsync()
        {
            await SignInLink.ClickAsync();
        }
    }
}