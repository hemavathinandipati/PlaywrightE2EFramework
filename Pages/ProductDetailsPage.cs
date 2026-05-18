using Microsoft.Playwright;
using SampleTest.Core.Base;
using System.Text.RegularExpressions;

namespace SampleTest.Pages
{
    public class ProductDetailsPage : BasePage
    {
        public ProductDetailsPage(IPage page) : base(page) { }

        private ILocator AddToCartButton =>
            Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("Add", RegexOptions.IgnoreCase) });

        private ILocator ProductTitle =>
            Page.Locator(".product-title");

        public async Task AddToCart()
        {
            var addToCartButton =
                Page.GetByRole(AriaRole.Button, new() { Name = "Add to cart" });

            await addToCartButton.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible
            });

            await addToCartButton.ClickAsync();
        }
      

        public async Task<string> GetProductName()
        {
            return await GetTextAsync(ProductTitle);
        }
    }
}