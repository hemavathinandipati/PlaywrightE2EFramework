using Microsoft.Playwright;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace SampleTest.Components
{
    public class ProductGridComponent
    {
        private readonly IPage _page;

        public ProductGridComponent(IPage page)
        {
            _page = page;
        }

        // -----------------------------
        // LOCATORS
        // -----------------------------
        private ILocator ProductCards =>
            _page.Locator("a.card[data-test^='product-']");

        private ILocator ProductNames =>
            _page.Locator("[data-test='product-name']");

        // -----------------------------
        // GRID LOADING
        // -----------------------------
        public async Task WaitForProductsToLoad()
        {
            await ProductCards.First.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // -----------------------------
        // PRODUCT LIST DATA
        // -----------------------------
        public async Task<List<string>> GetDisplayedProductNames()
        {
            await ProductNames.First.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });

            var texts = await ProductNames.AllInnerTextsAsync();

            return texts
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();
        }

        // -----------------------------
        // MAIN ACTION (REPLACES FIRST PRODUCT)
        // -----------------------------
        public async Task OpenProductByName(string name)
        {
            var product = _page.Locator($"a.card:has-text('{name}')");

            await product.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            await product.ScrollIntoViewIfNeededAsync();
            await product.ClickAsync();

            await _page.WaitForURLAsync(new Regex(@".*/product/.*"));
        }
    }
}