using Microsoft.Playwright;
using SampleTest.Core.Base;
using System.Threading.Tasks;

namespace SampleTest.Pages
{
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IPage page) : base(page) { }

        // -----------------------------
        // STEP BUTTONS
        // -----------------------------
        private ILocator Proceed1 => Page.Locator("[data-test='proceed-1']");
        private ILocator Proceed2 => Page.Locator("[data-test='proceed-2']");
        private ILocator Proceed3 => Page.Locator("[data-test='proceed-3']");

        // -----------------------------
        // BILLING
        // -----------------------------
        private ILocator Street => Page.Locator("[data-test='street']");
        private ILocator HouseNumber => Page.Locator("[data-test='house_number']");
        private ILocator City => Page.Locator("[data-test='city']");
        private ILocator State => Page.Locator("[data-test='state']");
        private ILocator PostalCode => Page.Locator("[data-test='postal_code']");
        private ILocator Country => Page.Locator("[data-test='country']");

        // Payment
        private ILocator PaymentMethod => Page.Locator("[data-test='payment-method']");
        private ILocator BankName => Page.Locator("[data-test='bank_name']");
        private ILocator AccountName => Page.Locator("[data-test='account_name']");
        private ILocator AccountNumber => Page.Locator("[data-test='account_number']");
        private ILocator ConfirmButton => Page.Locator("[data-test='finish']");

        private ILocator PaymentSuccess =>
            Page.Locator("[data-test='payment-success-message']");

        private ILocator OrderConfirmation =>
            Page.Locator("#order-confirmation");

        //Checkout steps
        public async Task ClickProceed1()
        {
            await Proceed1.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            await Proceed1.ClickAsync();

            
        }
        public async Task ClickProceed2()
        {
            await Proceed2.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            await Proceed2.ClickAsync();
        }

        public async Task ClickProceed3()
        {
            await Proceed3.WaitForAsync();
            await Proceed3.ClickAsync();
        }

        public async Task FillBillingAddress(
            string street,
            string houseNo,
            string city,
            string state,
            string postal,
            string country)
        {
            await Street.FillAsync(street);
            await HouseNumber.FillAsync(houseNo);
            await City.FillAsync(city);
            await State.FillAsync(state);
            await PostalCode.FillAsync(postal);
            await Country.SelectOptionAsync(country);
        }

        public async Task SelectPaymentMethod(string method)
            => await PaymentMethod.SelectOptionAsync(method);

        public async Task FillBankTransferDetails(
            string bank,
            string accountName,
            string accountNumber)
        {
            await BankName.FillAsync(bank);
            await AccountName.FillAsync(accountName);
            await AccountNumber.FillAsync(accountNumber);
        }

        public async Task ClickConfirm()
            => await ConfirmButton.ClickAsync();

        public async Task WaitForPaymentSuccess()
            => await PaymentSuccess.WaitForAsync();

        public async Task<string> GetOrderConfirmationText()
        {
            await OrderConfirmation.WaitForAsync();
            return await OrderConfirmation.InnerTextAsync();
        }

        public async Task<string> CaptureInvoiceNumberAsync()
        {
            var text = await GetOrderConfirmationText();
            var match = System.Text.RegularExpressions.Regex.Match(text, @"INV-\d+");
            return match.Success ? match.Value : null;
        }

        public async Task CompleteCheckoutFullyAsync()
        {
            await ClickProceed1();

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ClickProceed2();

            await FillBillingAddress(
                "Baker Street",
                "221B",
                "London",
                "London",
                "NW1 6XE",
                "GB"
            );

            await ClickProceed3();

            await SelectPaymentMethod("bank-transfer");

            await FillBankTransferDetails(
                "HSBC",
                "John Smith",
                "123456789"
            );

            await ClickConfirm();

            await WaitForPaymentSuccess();

            await ClickConfirm();

            // wait for confirmation page
            await OrderConfirmation.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
        }
    }
}