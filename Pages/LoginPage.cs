using Microsoft.Playwright;
using NUnit.Framework;
using SampleTest.Utilities;
using System.Threading.Tasks;

namespace SampleTest.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        // Locators
        private ILocator EmailInput => _page.Locator("#email");
        private ILocator PasswordInput => _page.Locator("#password");

        private ILocator LoginButton =>
            _page.GetByRole(AriaRole.Button, new() { Name = "Login" });

        private ILocator ErrorMessage =>
            _page.Locator(".alert-danger");

        public async Task LoginAsync(string email, string password)
        {
            // Navigate to login page
            await _page.GotoAsync($"{ConfigReader.BaseUrl}auth/login");

            // Ensure page is loaded
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var emailInput = EmailInput;

            // 🔥 Handle buggy page where login form doesn't render
            if (await emailInput.CountAsync() == 0)
            {
                throw new Exception("❌ BUG: Login page did not render email field");
            }

            await emailInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });

            // Fill login form
            await emailInput.FillAsync(email);
            await PasswordInput.FillAsync(password);

            await LoginButton.ClickAsync();

            // Wait for either success or failure
            await Task.WhenAny(
                _page.WaitForURLAsync("**/account"),
                _page.WaitForSelectorAsync("text=Invalid", new() { Timeout = 5000 })
            );
        }

        public async Task LoginInvalidAsync(string email, string password)
        {
            await _page.GotoAsync($"{ConfigReader.BaseUrl}auth/login");

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var emailInput = EmailInput;

            // 🔥 Handle buggy page
            if (await emailInput.CountAsync() == 0)
            {
                throw new Exception("❌ BUG: Login page did not render email field");
            }

            await emailInput.FillAsync(email);
            await PasswordInput.FillAsync(password);

            await LoginButton.ClickAsync();

            // Wait for error message
            await ErrorMessage.WaitForAsync();
        }

        public async Task<string> GetErrorMessage()
        {
            return await ErrorMessage.InnerTextAsync();
        }
    }
}