using Microsoft.Playwright;
using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using SampleTest.Utilities;

namespace SampleTest.Tests
{
    public class SearchProductTests : BaseTest
    {
        [Test]
        public async Task ValidSearchReturnsResults()
        {
            var homePage = new HomePage(Page);

            // Directly load app (product listing page)
            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Header.SearchAsync("pliers");

            await homePage.Products.WaitForProductsToLoad();

            var results = await homePage.Products.GetDisplayedProductNames();

            Assert.That(results.Count, Is.GreaterThan(0));
        }

        [Test]
        public async Task NonMatchingSearchShowsNoResultsMessage()
        {
            var homePage = new HomePage(Page);

            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Header.SearchAsync("zzzz_invalid_product_123");

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var products =
                Page.Locator("a.card[data-test^='product-']");

            await Expect(products)
                .ToHaveCountAsync(0);
        }
    }
}