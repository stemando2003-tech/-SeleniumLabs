using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

public class BrowserTest
{
    protected IWebDriver driver;
    protected WebDriverWait wait;
    protected const string Demo = "https://demoqa.com";

    [SetUp]
    public void StartBrowser()
    {
        var options = new ChromeOptions
        {
            PageLoadStrategy = PageLoadStrategy.Eager
        };
        driver = new ChromeDriver(options);
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(25);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(12));
    }

    [TearDown]
    public void CloseBrowser()
    {
        driver?.Dispose();
    }

    protected IWebElement Find(string css)
    {
        var locator = By.CssSelector(css);
        return wait.Until(d => d.FindElements(locator).FirstOrDefault());
    }

    protected void Scroll(IWebElement element)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].scrollIntoView({block:'center'});", element);
    }

    protected void Click(string css)
    {
        var locator = By.CssSelector(css);
        var element = wait.Until(d => d.FindElements(locator)
            .FirstOrDefault(candidate => candidate.Displayed && candidate.Enabled));
        Scroll(element);
        element.Click();
    }

    protected void PerformAndWait(Action action, Func<IWebDriver, bool> result, string message)
    {
        var resultWait = new WebDriverWait(driver, TimeSpan.FromSeconds(3)) { Message = message };
        resultWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

        for (var attempt = 1; ; attempt++)
        {
            action();
            try
            {
                resultWait.Until(result);
                return;
            }
            catch (WebDriverTimeoutException) when (attempt < 3)
            {
                TestContext.Progress.WriteLine($"Attempt {attempt}: {message} Retrying.");
            }
        }
    }

    protected void Open(string path)
    {
        var url = Demo + path;
        try
        {
            driver.Navigate().GoToUrl(url);
        }
        catch (WebDriverException error) when (
            error is WebDriverTimeoutException ||
            error.Message.Contains("net::ERR_CONNECTION_TIMED_OUT", StringComparison.Ordinal) ||
            error.Message.Contains("net::ERR_CONNECTION_RESET", StringComparison.Ordinal))
        {
            TestContext.Progress.WriteLine($"Retrying navigation to {url}: {error.Message}");
            driver.Navigate().GoToUrl(url);
        }
    }

    protected void EnterChoice(string css, string text)
    {
        Find(css).SendKeys(text);
        var option = wait.Until(d => d.FindElements(By.CssSelector("[role='option'], [id*='-option-']"))
            .FirstOrDefault(candidate => candidate.Displayed && candidate.Text == text));
        Scroll(option);
        option.Click();
    }

    protected void CheckNewWindow(Action openWindow, string expectedUrl)
    {
        var original = driver.CurrentWindowHandle;
        var oldWindows = driver.WindowHandles;
        openWindow();
        var newWindow = wait.Until(d => d.WindowHandles.Except(oldWindows).FirstOrDefault());
        driver.SwitchTo().Window(newWindow);
        wait.Until(d => d.Url != "about:blank");
        Assert.That(driver.Url.TrimEnd('/'), Is.EqualTo(expectedUrl.TrimEnd('/')));
        driver.Close();
        driver.SwitchTo().Window(original);
    }
}
