using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using System.Threading.Tasks;

namespace SampleTest.Tests
{
    public class CartUpdateTests : BaseTest
    {
        // Helper: ensures item exists in cart first        
        private async Task AddItemToCart()
        {
            var home = new HomePage(Page);

            await home.NavigateAsync();
            await home.Products.WaitForProductsToLoad();

            await home.Products.OpenProductByName("Combination Pliers");

            await Page.Locator("[data-test='add-to-cart']").ClickAsync();
        }

        // Increase quantity
        [Test]
        public async Task UserCanIncreaseItemQuantity()
        {
            await AddItemToCart();

            var cart = new CartPage(Page);
            await cart.Open();

            var qty = Page.Locator("input[type='number']");
            var cartCount = Page.Locator("[data-test='cart-quantity']");

            await qty.FillAsync("2");
            await qty.PressAsync("Enter"); // ensure update triggers

            // ✅ UI validation
            await Expect(qty).ToHaveValueAsync("2");

            // 🔥 System validation (important)
            await Expect(cartCount).ToHaveTextAsync("2");
        }

        // Decrease quantity
        [Test]
        public async Task UserCanDecreaseItemQuantity()
        {
            await AddItemToCart();

            var cart = new CartPage(Page);
            await cart.Open();

            var qty = Page.Locator("input[type='number']");

            await qty.FillAsync("3");
            await qty.FillAsync("1");

            await Expect(qty).ToHaveValueAsync("1");
        }

        // Remove item
        [Test]
        public async Task UserCanRemoveItemFromCart()
        {
            await AddItemToCart();

            var cart = new CartPage(Page);
            await cart.Open();

            var removeBtn = Page.Locator("a.btn.btn-danger").First;

            await removeBtn.ClickAsync();

            var items = Page.Locator("[data-test='product-title']");

            await Expect(items).ToHaveCountAsync(0);
        }

        // Total updates after quantity change
        [Test]
        public async Task CartTotalUpdatesWhenQuantityChanges()
        {
            await AddItemToCart();

            var cart = new CartPage(Page);
            await cart.Open();

            var qty = Page.Locator("input[type='number']");
            var price = Page.Locator("[data-test='product-price']");
            var total = Page.Locator("[data-test='cart-total']");

            await qty.FillAsync("2");

            var unitPrice = await price.InnerTextAsync();
            await Expect(total).ToContainTextAsync(unitPrice.Replace("$", ""));
        }
    }
}