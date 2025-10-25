using Allure.Net.Commons;
using ProjectWithBdd.Pages;
using ProjectWithBdd.Utils;
using Reqnroll;
using Allure.NUnit.Attributes;

namespace ProjectWithBdd.StepDefinitions;

// атрибут для Reqnroll, чтобы связать шаги с методами
[Binding]
public class LoginStepDefinitions
{
    private readonly LoginPage _loginPage = new LoginPage();
    private readonly ProductListPage _productListPage = new ProductListPage();

    [Given("I am on the login page")]
    [AllureStep("Navigate to the login page")]
    public void GivenIAmOnTheLoginPage()
    {
        LoggerUtils.LogStep("Navigating to login page", () => _loginPage.OpenLoginPage());
    }

    [When("I login with standard user")]
    [AllureStep("Perform login with standard user credentials")]
    [AllureTag("smoke")]
    [AllureSeverity(SeverityLevel.critical)]
    public void WhenILoginWithStandardUser()
    {
        LoggerUtils.LogStep
        ("Logging in with standard user",
            () => _loginPage.LoginWithStandardUser());
    }

    [Then("I should see the products label on the page")]
    [AllureStep("Verify that the products label is present on the page")]
    public void ThenIShouldSeeTheProductsLabelOnThePage()
    {
        LoggerUtils.LogStep("Verifying products label is present", () =>
        {
            Assert.That(_productListPage.IsProductLabelPresentOnPage(),
                Is.True, "Products label is not present on page");
        });
    }

    [When("I enter username (.*) and password (.*)")]
    [AllureStep("Enter username and password")]
    [AllureTag("regression")]
    [AllureSeverity(SeverityLevel.trivial)]
    [AllureOwner("ElenaOv")]
    [AllureSuite("Login")]
    public void WhenIEnterUsernameAndPassword(string username, string password)
    {
        LoggerUtils.LogStep(
            $"Entering username: {username} and password: {password}",
            () => _loginPage.SetUserName(username).SetPassword(password));
    }

    [When("I click the login button")]
    [AllureStep("Click the login button")]
    public void WhenIClickTheLoginButton()
    {
        LoggerUtils.LogStep("Clicking login button", () => _loginPage.ClickLoginButton());
    }

    [Then("I should see the error message: \"(.*)\"")]
    [AllureStep("Verify error message")]
    public void ThenIShouldSeeTheErrorMessage(string expectedError)
    {
        LoggerUtils.LogStep("Verifying error message", () =>
        {
            string actualError = _loginPage.GetErrorMessage();
            Assert.That(actualError, Is.EqualTo(expectedError),
                "Error message doesn't match the expected one.");
        });
    }
}