using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SampleTest.Components
{
    public class CartItemComponent
    {
        private readonly IPage _page;

        public CartItemComponent(IPage page)
        {
            _page = page;
        }

        // ----------------------------
        // LOCATORS
        // ----------------------------

        private ILocator ProductName =>
            _page.Locator("[data-test='product-title']").First;

        private ILocator Price =>
            _page.Locator("[data-test='product-price']").First;

        private ILocator QuantityInput =>
            _page.Locator("[data-test='product-quantity']").First;

        private ILocator RemoveButton =>
            _page.Locator("button:has(svg[data-icon='xmark'])").First;

        // ----------------------------
        // READ METHODS
        // ----------------------------

        public async Task<string> GetProductName()
        {
            return (await ProductName.InnerTextAsync()).Trim();
        }

        public async Task<string> GetPrice()
        {
            return (await Price.InnerTextAsync()).Trim();
        }

        public async Task<string> GetQuantity()
        {
            return await QuantityInput.InputValueAsync();
        }

        // ----------------------------
        // ACTIONS
        // ----------------------------

        public async Task UpdateQuantity(string quantity)
        {
            await QuantityInput.FillAsync(quantity);

            // trigger Angular update
            await QuantityInput.PressAsync("Tab");
        }

        public async Task RemoveItem()
        {
            var removeButton = _page.Locator("a.btn.btn-danger");

            await removeButton.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            await removeButton.ClickAsync();
        }
    }
}