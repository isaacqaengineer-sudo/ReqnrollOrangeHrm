using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace ReqnrollOrangeHrm.Pages
{
    [Binding]
    public class LoginFunctionality
    {
        private readonly IPage _page;
        private readonly ILocator _usernameInput;
        private readonly ILocator _passwordInput;
        private readonly ILocator _loginButton;
        private readonly ILocator _DashBoard;
        public LoginFunctionality(IPage page)
        {
            this._page = page;
            _usernameInput = _page.Locator("//input[@placeholder='Username']");
            _passwordInput = _page.Locator("//input[@placeholder='Password']");
            _loginButton = _page.Locator("//button[text()=' Login ']");
            _DashBoard = _page.Locator("//h6[text()='Dashboard']");
        }

        public async Task ValidateLoginPageAsync()
        {
            await Expect(_usernameInput).ToBeVisibleAsync();
        }
        public async Task EnterUsernameAndPassword(string username, string password)
        {
            await _usernameInput.FillAsync(username);
            await _passwordInput.FillAsync(password);
        }

        public async Task ClickLoginButton()
        {
            await _loginButton.ClickAsync();
        }
        public async Task dashboardValid()
        {
            await _DashBoard.WaitForAsync();
            await  Expect(_DashBoard).ToBeVisibleAsync();
        }
    }
}
