using Allure.Net.Commons;
using log4net;
using log4net.Config;
using NUnit.Framework.Interfaces;
using ProjectWithBdd.Pages;
using ProjectWithBdd.Utils;

namespace ProjectWithBdd.Tests;

public class BaseTest : BasePage
{
    private readonly ScreenShotUtils _screenshotUtils = new ScreenShotUtils();
    
    // настройка логирования
    [OneTimeSetUp]
    public void SetupLogging()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
        string logDir = Path.Combine(projectRoot, "Logs");
        Directory.CreateDirectory(logDir);
        string logPath = Path.Combine(logDir, "test.log");
        GlobalContext.Properties["LogFileName"] = logPath;
        var configPath = Path.Combine(projectRoot, "log4net.config");
        XmlConfigurator.Configure(new FileInfo(configPath));
        LoggerUtils.Initialize(configPath, logPath); 
        LoggerUtils.Info("Логгер готов");
    }

    [SetUp]
    public void Setup()
    {
        LoggerUtils.Info("Открываю браузер");
    }
    
    [TearDown]
    
    public void TearDown()
    {
        try
        {
            // скриншот падания, до закрытия браузера
            var context = TestContext.CurrentContext;
            if (context.Result.Outcome.Status == TestStatus.Failed)
            {
                AllureLifecycle.Instance.UpdateTestCase(x =>
                {
                    x.attachments.Add(new Attachment
                    {
                        name = "Failure Screenshot",
                        type = "image/png",
                        source = _screenshotUtils.SaveScreenshotAndReturnFileName()
                    }) ;
                });
            }
        }
        finally
        {
            LoggerUtils.Info("Закрываю браузер");
            DriverManager.CloseBrowser();  // Это всегда выполнится
        }
    }
}