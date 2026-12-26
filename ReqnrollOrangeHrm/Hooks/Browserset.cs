using Microsoft.Playwright;
using NUnit.Framework;
using ReqnrollOrangeHrm.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqnrollOrangeHrm.Base
{
    [Binding]
    public class Browserset
    {
        protected IPlaywright playwright;
        protected IBrowser browser;
        protected IBrowserContext context;
        protected IPage page;
        [BeforeScenario(Order = 1)]
        public async Task UrlLoad()
        {
            playwright = await Playwright.CreateAsync();
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            context = await browser.NewContextAsync();
            page = await context.NewPageAsync();
            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            Allpages.initializeD(page);
        }
        [AfterScenario(Order = 3)]
        public async Task CloseBrowser()
        {
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}