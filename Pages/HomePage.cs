using Microsoft.Playwright;
using SampleTest.Components;
using SampleTest.Utilities;
using System.Threading.Tasks;

namespace SampleTest.Pages
{
    public class HomePage
    {
        private readonly IPage _page;

        public HeaderComponent Header { get; }
        public ProductGridComponent Products { get; }
        public FilterSidebarComponent Filters { get; }

        public HomePage(IPage page)
        {
            _page = page;

            Header = new HeaderComponent(page);
            Products = new ProductGridComponent(page);
            Filters = new FilterSidebarComponent(page);
        }

        // Navigation
        public async Task NavigateAsync()
        {
            await _page.GotoAsync(
                ConfigReader.BaseUrl,
                new()
                {
                     WaitUntil = WaitUntilState.DOMContentLoaded,
                     Timeout = 60000
                });
            
            await _page.Locator("[data-test='nav-home']").WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
        }

        public async Task ClickHome()
        {
            await _page.ClickAsync("text=Home");
        }
    }
}