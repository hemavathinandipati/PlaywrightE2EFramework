using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace SampleTest.Tests
{
    public class AddToCartTests : BaseTest
    {
        // 🔹 Helper: performs action only (no assertions)
        private async Task AddProduct(HomePage homePage, string productName)
        {
            await homePage.NavigateAsync();
            await homePage.Products.WaitForProductsToLoad();

            await homePage.Products.OpenProductByName(productName);

            await Page.Locator("[data-test='add-to-cart']").ClickAsync();
        }

        // 🔹 Cart counter updates
        [Test]
        public async Task AddToCartUpdatesCartCounter()
        {
            var home = new HomePage(Page);

            await AddProduct(home, "Combination Pliers");

            var cartCount = Page.Locator("[data-test='cart-quantity']");

            await Expect(cartCount).ToBeVisibleAsync();
            await Expect(cartCount).ToHaveTextAsync("1");
        }

        // 🔹 Product appears in cart
        [Test]
        public async Task AddedProductAppearsInCartWithCorrectDetails()
        {
            var home = new HomePage(Page);

            await AddProduct(home, "Combination Pliers");

            var cart = new CartPage(Page);
            await cart.Open();

            await cart.AssertProductInCartAsync("Combination Pliers");
        }

        // 🔹 Quantity is correct
        [Test]
        public async Task CartShowsCorrectQuantityAfterAddingProduct()
        {
            var home = new HomePage(Page);

            await AddProduct(home, "Combination Pliers");

            var cart = new CartPage(Page);
            await cart.Open();

            var qty = Page.Locator("input[type='number']");

            await Expect(qty).ToHaveValueAsync("1");
        }

        // 🔹 Adding same product twice
        [Test]
        public async Task AddingSameProductIncreasesCartCount()
        {
            var home = new HomePage(Page);

            await home.NavigateAsync();
            await home.Products.WaitForProductsToLoad();

            await home.Products.OpenProductByName("Combination Pliers");

            var add = Page.Locator("[data-test='add-to-cart']");

            await add.ClickAsync();
            await add.ClickAsync();

            var cartCount = Page.Locator("[data-test='cart-quantity']");

            await Expect(cartCount).ToBeVisibleAsync();
            await Expect(cartCount).ToHaveTextAsync("2");
        }

        // 🔹 Price is displayed
        [Test]
        public async Task CartDisplaysProductPrice()
        {
            var home = new HomePage(Page);

            await AddProduct(home, "Combination Pliers");

            var cart = new CartPage(Page);
            await cart.Open();

            var price = Page.Locator("[data-test='product-price']");

            await Expect(price).ToContainTextAsync("$");
        }
    }
}