using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace ProjectWithBdd.Utils;

public class DriverManager
{
    private static IWebDriver? _driver;

    public static IWebDriver Driver
    {
        get
        {
            if (_driver == null)
            {
                _driver = Init();
            }
            return _driver;
        }
    }
    
    private static IWebDriver Init()
    {
        IWebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        return driver;
    }
    
    public static void CloseBrowser()
    {
        if (_driver != null)
        {
            LoggerUtils.Info("Закрываю браузер");
            try
            {
                _driver.Quit();
                _driver.Dispose(); // убивает процессы
            }
            catch (Exception ex)
            {
                LoggerUtils.Error($"Ошибка при закрытии браузера: {ex.Message}");
            }
            finally
            {
                _driver = null; 
            }
        }
    }
}