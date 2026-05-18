using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SampleTest.Pages;
using SampleTest.Utilities;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SampleTest.Tests
{
    [TestFixture]
    public class LoginTests : PageTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public void Setup()
        {
            _loginPage = new LoginPage(Page);
        }

        [Test]
        public async Task ValidCredentials_ShouldLoginSuccessfully()
        {
            // Act
            await _loginPage.LoginAsync(
                ConfigReader.Email,
                ConfigReader.Password);


            // Assert
            await Expect(Page)
                .ToHaveURLAsync($"{ConfigReader.BaseUrl}account");
        }

        [Test]
        public async Task InvalidCredentials_ShouldDisplayErrorMessage()
        {
            // Act
            await _loginPage.LoginInvalidAsync(
                "invalid@test.com",
                "wrongpassword");

            // Assert
            await Expect(Page.Locator(".alert-danger"))
                .ToBeVisibleAsync();

            string errorMessage = await _loginPage.GetErrorMessage();

            Assert.That(
                errorMessage,
                Does.Contain("Invalid email or password"));
        }

        [Test]
        public async Task Login_ShouldPersistDuringNavigation_UntilLogout()
        {
            // Act
            await _loginPage.LoginAsync(
                ConfigReader.Email,
                ConfigReader.Password);

            // Verify successful login
            await Expect(Page)
                .ToHaveURLAsync($"{ConfigReader.BaseUrl}account");

            // Navigate around the site
            await Page.GotoAsync($"{ConfigReader.BaseUrl}");

            // Return to account page
            await Page.GotoAsync($"{ConfigReader.BaseUrl}account");

            // Verify session still exists
            await Expect(Page)
                .ToHaveURLAsync($"{ConfigReader.BaseUrl}account");
        }

        [Test]
        public async Task LoggedInUser_Should_ShowAuthenticatedState()
        {
            await _loginPage.LoginAsync(
                ConfigReader.Email,
                ConfigReader.Password);

            await Expect(Page).ToHaveURLAsync(new Regex("account"));

            // 🔥 Step 1: Open user menu
            var userMenu = Page
                .Locator("[data-test=nav-menu], [data-test=nav-user-menu]")
                .First;

            await Expect(userMenu).ToBeVisibleAsync();
            await userMenu.ClickAsync();

            // 🔥 Step 2: Assert Sign out (use data-test = BEST)
            await Expect(Page.Locator("[data-test=nav-sign-out]"))
                .ToBeVisibleAsync();

            // 🔥 Step 3: Ensure Sign in is NOT visible
            await Expect(Page.GetByText("Sign in", new() { Exact = true }))
                .Not.ToBeVisibleAsync();
        }

        [Test]
        public async Task User_Should_Be_Able_To_Logout()
        {
            await _loginPage.LoginAsync(
                ConfigReader.Email,
                ConfigReader.Password);

            await Expect(Page).ToHaveURLAsync(new Regex("account"));

            // Open dropdown
            var userMenu = Page.Locator("[data-test=nav-menu], [data-test=nav-user-menu]");
            await userMenu.ClickAsync();

            // Click Sign out
            await Page.GetByText("Sign out", new() { Exact = true }).ClickAsync();

            // 🔥 Validate logged out state
            await Expect(Page.GetByText("Sign in", new() { Exact = true }))
                .ToBeVisibleAsync();
        }

        [Test]
        public async Task Username_Should_Display_Correctly()
        {
            // Arrange + Act
            await _loginPage.LoginAsync(
                ConfigReader.Email,
                ConfigReader.Password);

            // Ensure login success
            await Expect(Page).ToHaveURLAsync(new Regex("account"));

            // 🔥 Get ONLY the visible user menu element
            var userMenu = Page
                .Locator("[data-test=nav-menu], [data-test=nav-user-menu]")
                .First;

            await Expect(userMenu).ToBeVisibleAsync();

            // Optional debug (keep while stabilizing)
            var text = await userMenu.InnerTextAsync();
            TestContext.Progress.WriteLine($"USER MENU TEXT = {text}");

            // 🔥 Critical assertion (this catches the bug)
            await Expect(userMenu).ToHaveTextAsync("Jane Doe");
        }
    }
}