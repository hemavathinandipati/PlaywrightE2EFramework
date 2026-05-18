using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using SampleTest.Utilities;

namespace SampleTest.Tests
{
    public class ProductListTests : BaseTest
    {
        [Test]
        public async Task ProductsAreDisplayedOnHomePage()
        {
            var homePage = new HomePage(Page);

            // Direct navigation to base URL (Products page)
            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Products.WaitForProductsToLoad();

            var products = await homePage.Products.GetDisplayedProductNames();

            Assert.That(products.Count, Is.GreaterThan(0));
        }

        [Test]
        public async Task UserCanOpenProductFromListByName()
        {
            var homePage = new HomePage(Page);

            // Directly open product listing page
            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Products.WaitForProductsToLoad();

            await homePage.Products.OpenProductByName("Combination Pliers");

            Assert.That(Page.Url, Does.Contain("/product/"));
        }
    }
}