using Reqnroll;
using ReqnrollOrangeHrm.Pages;
using System;
using ReqnrollOrangeHrm.Pages;
using ReqnrollOrangeHrm.Base;

namespace ReqnrollOrangeHrm.StepDefinitions
{
    [Binding]
    public class LoginStepDefFile
    {
        [Given("The user is on the LoginPage")]
        public async Task GivenTheUserIsOnTheLoginPage()
        {
            Browserset b = new Browserset();
            await b.UrlLoad();
        }

        [When("The user enters Username as {string} and Password as {string}")]
        public async Task WhenTheUserEntersUsernameAsAndPasswordAs(string admin, string p1)
        {
            await Allpages.login.EnterUsernameAndPassword(admin, p1);
        }


        [When("The user clicks on the Login button")]
        public async Task WhenTheUserClicksOnTheLoginButton()
        {
            await Allpages.login.ClickLoginButton();
        }

        [Then("the user should be redirected to the Dashboard")]
        public async Task ThenTheUserShouldBeRedirectedToTheDashboard()
        {
            //await Task.Delay(1000); // Simulate delay
            await Allpages.login.dashboardValid();
        }

        [Then("The admin button is vosible")]
        public void ThenTheAdminButtonIsVosible()
        {
            throw new PendingStepException();
        }


    }
}
