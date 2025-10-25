using OpenQA.Selenium;
using Allure.NUnit.Attributes;
using ProjectWithBdd.Utils;

namespace ProjectWithBdd.Pages;

public class LoginPage : BasePage
{
    private readonly By _userNameField = By.Id("user-name");
    private readonly By _passwordField = By.Id("password");
    private readonly By _loginButtonField = By.Id("login-button");
    private readonly By _errorMessageBy = By.CssSelector(".error-message-container.error");
    public readonly string StandardUsername = "standard_user";
    public readonly string DefaultPassword = "secret_sauce";

    [AllureStep("Ввод имени пользователя: {userName}")]
    public LoginPage SetUserName(string userName)
    {
        return LoggerUtils.LogStep($"Ввод имени пользователя: '{userName}'", () =>
        {
            var element = WaitForElementAndReturn(_userNameField);
            element.SendKeys(userName);
            return this;
        });
    }

    [AllureStep("Ввод пароля: {password}")]
    public LoginPage SetPassword(string password)
    {
        return LoggerUtils.LogStep($"Ввод пароля: '{password}'", () =>
        {
            var element = WaitForElementAndReturn(_passwordField);  
            element.SendKeys(password);
            return this;
        });
    }
    
    [AllureStep("Клик по кнопке логина")]
    public ProductListPage ClickLoginButton()
    {
        return LoggerUtils.LogStep($"Клик по кнопке логина", () =>
        {
            var loginButton = WaitForElementAndReturn(_loginButtonField);
            loginButton.Click();
            return new ProductListPage();
        });
    }

    public string GetErrorMessage()
    {
        var errorElement = WaitForElementAndReturn(_errorMessageBy);
        return errorElement.Text;
    }

    [AllureStep("Логин под стандартным пользователем")]
    public ProductListPage LoginWithStandardUser()
    {
        return LoggerUtils.LogStep($"Логин под стандартным пользователем", () =>
        {
            return Login(StandardUsername, DefaultPassword);
        });
    }
    
    [AllureStep("Логин с именем и паролем: {username}, {password}")]
    private ProductListPage Login(string username, string password)
    {
        return LoggerUtils.LogStep($"Логин с именем и паролем: '{username}', '{password}'", () =>
        {
            SetUserName(username);
            SetPassword(password);
            return ClickLoginButton();
        });
    }
}