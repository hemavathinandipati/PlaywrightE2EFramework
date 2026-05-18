using Microsoft.Playwright;
using SampleTest.Core.Base;
using System.Threading.Tasks;

namespace SampleTest.Pages
{
    public class OrderHistoryPage : BasePage
    {
        public OrderHistoryPage(IPage page) : base(page) { }

        private ILocator Menu => Page.Locator("[data-test='nav-menu']");
        private ILocator MyInvoices => Page.Locator("[data-test='nav-my-invoices']");

        private ILocator InvoiceRows => Page.Locator("table tbody tr");
        private ILocator FirstInvoiceDetails =>
            Page.Locator("a.btn.btn-sm.btn-primary").First;

        private ILocator GeneralInfo => Page.Locator("text=General Information");
        private ILocator BillingAddress => Page.Locator("text=Billing Address");
        private ILocator PaymentInfo => Page.Locator("text=Payment Information");

        public async Task OpenInvoicesAsync()
        {
            await Page.Locator("[data-test='nav-menu']").ClickAsync();
            await Page.Locator("[data-test='nav-my-invoices']").ClickAsync();

            await Page.WaitForURLAsync("**/account/invoices");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<bool> HasInvoicesAsync()
        {
            await Page.WaitForSelectorAsync("table tbody tr");

            var rows = await Page.Locator("table tbody tr").CountAsync();
            return rows > 0;
        }

        public async Task<bool> TryOpenFirstInvoiceAsync()
        {
            var detailsButton = Page
                .Locator("a.btn.btn-sm.btn-primary")
                .First;

            if (await detailsButton.CountAsync() == 0)
                return false;

            await detailsButton.ClickAsync();

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            return true;
        }

        public async Task<bool> IsValidInvoicePageAsync()
        {
            await Page.WaitForTimeoutAsync(500);

            var invalidText = await Page.Locator("text=This invoice doesn't exist").CountAsync();
            if (invalidText > 0)
                return false;

            var hasGeneral = await Page.Locator("h3:has-text('General Information')").CountAsync();
            var hasBilling = await Page.Locator("h3:has-text('Billing Address')").CountAsync();
            var hasPayment = await Page.Locator("h3:has-text('Payment Information')").CountAsync();

            return hasGeneral > 0 && hasBilling > 0 && hasPayment > 0;
        }
    }
}