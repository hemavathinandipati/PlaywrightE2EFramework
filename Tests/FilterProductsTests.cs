using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using SampleTest.Utilities;

namespace SampleTest.Tests
{
    public class FilterProductTests : BaseTest
    {
        [Test]
        public async Task SelectingCategoryFiltersProducts()
        {
            var homePage = new HomePage(Page);

            //await homePage.NavigateAsync();
            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Filters.SelectCategory("Hand Tools");

            await homePage.Products.WaitForProductsToLoad();

            var products = await homePage.Products.GetDisplayedProductNames();

            Assert.That(products.Count, Is.GreaterThan(0));
        }

        [Test]
        public async Task SelectingSubCategoryFiltersProducts()
        {
            var homePage = new HomePage(Page);

            //await homePage.NavigateAsync();
            await Page.GotoAsync(ConfigReader.BaseUrl);

            await homePage.Filters.SelectSubCategory("Pliers");

            await homePage.Products.WaitForProductsToLoad();

            var products = await homePage.Products.GetDisplayedProductNames();

            Assert.That(products.Count, Is.GreaterThan(0));
        }
    }
}