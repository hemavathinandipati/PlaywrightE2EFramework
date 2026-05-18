using Microsoft.Playwright;

namespace SampleTest.Components
{
    public class ProductCardComponent
    {
        private readonly ILocator _root;

        public ProductCardComponent(ILocator root)
        {
            _root = root;
        }

        private ILocator Name =>
            _root.Locator("[data-test='product-name']");

        private ILocator Price =>
            _root.Locator("[data-test='unit-price']");

        private ILocator Description =>
            _root.Locator("[data-test='product-description']");

        public async Task<string> GetName()
        {
            return await Name.InnerTextAsync();
        }

        public async Task<string> GetPrice()
        {
            return await Price.InnerTextAsync();
        }

        public async Task<string> GetDescription()
        {
            return await Description.InnerTextAsync();
        }

        public async Task WaitForCard()
        {
            await Name.WaitForAsync();
        }
    }
}