using Microsoft.Playwright;
using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using SampleTest.Utilities;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SampleTest.Tests
{
    public class CheckoutTests : BaseTest
    {
        [Test]
        public async Task UserCanCompleteFullCheckoutFlow()
        {
            var login = new LoginPage(Page);

            await login.LoginAsync(ConfigReader.Email, ConfigReader.Password);
           
            await Expect(Page).ToHaveURLAsync(new Regex(@".*/account"));
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var home = new HomePage(Page);
            await home.NavigateAsync();
            await home.Products.WaitForProductsToLoad();
            await home.Products.OpenProductByName("Combination Pliers");

            await Page.Locator("[data-test='add-to-cart']").ClickAsync();

            var cart = new CartPage(Page);
            await cart.Open();

            var checkout = new CheckoutPage(Page);
            await checkout.CompleteCheckoutFullyAsync();

            var invoiceId = await checkout.CaptureInvoiceNumberAsync();

            Assert.That(invoiceId, Is.Not.Null);
        }
    }
}