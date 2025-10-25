using OpenQA.Selenium;
using Allure.NUnit.Attributes;
using ProjectWithBdd.Utils;

namespace ProjectWithBdd.Pages;

public class ProductListPage : BasePage
{
    private readonly By _productLabel = By.XPath("//span[text()='Products']");
    
    [AllureStep("Переход на страницу с товарами / витрину")]
    public bool IsProductLabelPresentOnPage()
    {
        return LoggerUtils.LogStep<bool>("Проверка отображения лейбла продукта", () =>
        {
            try
            {
                var element = WaitForElementAndReturn(_productLabel);
                return element.Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        });
    }
}