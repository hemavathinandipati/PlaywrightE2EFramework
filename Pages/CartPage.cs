using Microsoft.Playwright;
using SampleTest.Core.Base;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

namespace SampleTest.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IPage page) : base(page) { }

        public async Task Open()
        {
            await Page.Locator("[data-test='nav-cart']").ClickAsync();

            await Page.Locator("[data-test='product-title']")
                .First
                .WaitForAsync(new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 15000
                });
        }

        public async Task<bool> HasItemsAsync()
        {
            var items = Page.Locator("[data-test='product-title']");
            return await items.CountAsync() > 0;
        }

        public async Task AssertProductInCartAsync(string productName)
        {
            var product = Page.Locator("[data-test='product-title']");
            await Expect(product).ToContainTextAsync(productName);
        }
    }
}