using NUnit.Framework;
using SampleTest.Core.Base;
using SampleTest.Pages;
using SampleTest.Utilities;
using System.Threading.Tasks;

namespace SampleTest.Tests
{
    public class OrderHistoryTests : BaseTest
    {
        [Test]
        public async Task UserCanViewOrderHistory()
        {
            var login = new LoginPage(Page);
            await login.LoginAsync(ConfigReader.Email, ConfigReader.Password);

            var orderHistory = new OrderHistoryPage(Page);

            await orderHistory.OpenInvoicesAsync();

            Assert.That(await orderHistory.HasInvoicesAsync(), Is.True,
                "No invoices found");

            var opened = await orderHistory.TryOpenFirstInvoiceAsync();

            Assert.That(opened, Is.True,
                "Could not open invoice details");

            var valid = await orderHistory.IsValidInvoicePageAsync();

            Assert.That(valid, Is.True,
                "Invoice page invalid or missing sections");
        }
    }
}