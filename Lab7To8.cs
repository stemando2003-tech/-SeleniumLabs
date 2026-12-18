using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

[TestFixture]
public class Lab7To8 : BrowserTest
{
    [Test, Category("Lab7")]
    public void Test19_SelectMenu()
    {
        Open("/select-menu");
        EnterChoice("#withOptGroup input", "A root option");
        EnterChoice("#selectOne input", "Ms.");
        new SelectElement(Find("#oldSelectMenu")).SelectByText("Black");
        var multi = "input[id^='react-select-4']";
        EnterChoice(multi, "Black");
        EnterChoice(multi, "Red");
        Find(multi).SendKeys(Keys.Escape);
        new SelectElement(Find("#cars")).SelectByText("Opel");

        Assert.That(Find("#withOptGroup").Text, Does.Contain("A root option"));
        Assert.That(Find("#selectOne").Text, Does.Contain("Ms."));
        Assert.That(new SelectElement(Find("#oldSelectMenu")).SelectedOption.Text, Is.EqualTo("Black"));
        var colors = Find(multi).FindElement(By.XPath(
            "./ancestor::div[.//*[normalize-space()='Black'] and .//*[normalize-space()='Red']][1]"));
        Assert.That(colors.Text, Does.Contain("Black").And.Contain("Red"));
        Assert.That(new SelectElement(Find("#cars")).SelectedOption.Text, Is.EqualTo("Opel"));
    }

    [Test, Category("Lab7")]
    public void Test20_Sortable()
    {
        Open("/sortable");
        Click("#demo-tab-list");
        var locator = By.CssSelector("#demo-tabpane-list .list-group-item");
        var entries = new[] { "One", "Two", "Three", "Four", "Five", "Six" };
        Assert.That(driver.FindElements(locator).Select(row => row.Text),
            Is.EqualTo(entries));

        foreach (var entry in entries.Skip(1))
        {
            PerformAndWait(() =>
            {
                var rows = driver.FindElements(locator);
                var first = rows[0];
                if (first.Text == entry)
                    return;

                var source = rows.Single(row => row.Text == entry);
                Scroll(Find("#demo-tabpane-list"));
                new Actions(driver)
                    .ClickAndHold(source)
                    .MoveByOffset(0, -8)
                    .MoveToElement(first, 0, -first.Size.Height / 4)
                    .Pause(TimeSpan.FromMilliseconds(150))
                    .MoveByOffset(2, -2)
                    .Pause(TimeSpan.FromMilliseconds(150))
                    .Release()
                    .Perform();
            }, d => d.FindElements(locator).FirstOrDefault()?.Text == entry,
                $"After dragging '{entry}', it should be the first item.");
        }

        var result = driver.FindElements(locator).Select(row => row.Text);
        Assert.That(result, Is.EqualTo(entries.Reverse()));
    }

    [Test, Category("Lab7")]
    public void Test21_Selectable()
    {
        Open("/selectable");
        Click("#demo-tab-grid");
        var cells = driver.FindElements(By.CssSelector("#gridContainer li"));
        foreach (var cell in cells)
        {
            Scroll(cell);
            cell.Click();
        }
        Assert.That(driver.FindElements(By.CssSelector("#gridContainer li.active")).Count, Is.EqualTo(9));

        foreach (var cell in cells)
            cell.Click();
        Assert.That(driver.FindElements(By.CssSelector("#gridContainer li.active")), Is.Empty);

        cells.Single(cell => cell.Text == "Five").Click();
        Assert.That(Find("#gridContainer li.active").Text, Is.EqualTo("Five"));
        Assert.That(driver.FindElements(By.CssSelector("#gridContainer li.active")).Count, Is.EqualTo(1));
    }

    [Test, Category("Lab8")]
    public void Test22_InvalidLoginAndRegistrationWithoutCaptcha()
    {
        Open("/login");
        Find("#userName").SendKeys("student_" + Guid.NewGuid().ToString("N"));
        Find("#password").SendKeys("WrongPassword1!");
        Click("#login");
        wait.Until(d => d.FindElement(By.Id("name")).Text == "Invalid username or password!");
        Click("#newUser");
        Find("#firstname").SendKeys("Aleksandr");
        Find("#lastname").SendKeys("Dingis");
        Find("#userName").SendKeys("student_" + Guid.NewGuid().ToString("N")[..12]);
        Find("#password").SendKeys("a");
        Click("#register");
        Assert.That(wait.Until(d => d.FindElement(By.Id("name")).Text.Contains("Please verify reCaptcha")));
    }

    [Test, Explicit("Нужно пройти капчу!"), Category("Lab8")]
    public void Test22_RegistrationWithManualCaptcha()
    {
        Open("/login");
        Click("#newUser");
        Find("#firstname").SendKeys("Aleksandr");
        Find("#lastname").SendKeys("Dingis");
        Find("#userName").SendKeys("student_" + Guid.NewGuid().ToString("N")[..12]);
        Find("#password").SendKeys("a");

        WaitForManualCaptcha();
        Click("#register");
        Assert.That(wait.Until(d =>
        {
            var message = d.FindElement(By.Id("name")).Text;
            return message.Contains("eight characters") && message.Contains("one digit");
        }));

        Find("#password").Clear();
        Find("#password").SendKeys("Student123!");
        WaitForManualCaptcha();
        Click("#register");

        var alert = wait.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        });
        Assert.That(alert.Text, Does.Contain("User Register Successfully"));
        alert.Accept();
    }

    private void WaitForManualCaptcha()
    {
        var locator = By.CssSelector("iframe[title='reCAPTCHA']");
        var widgetWait = new WebDriverWait(driver, TimeSpan.FromSeconds(12))
        {
            Message = "DemoQA did not display the reCAPTCHA checkbox required by this registration test."
        };
        var frame = widgetWait.Until(d => d.FindElements(locator).FirstOrDefault(candidate => candidate.Displayed));
        Scroll(frame);
        var manualWait = new WebDriverWait(driver, TimeSpan.FromMinutes(3));
        manualWait.Until(d =>
        {
            d.SwitchTo().Frame(d.FindElement(locator));
            try
            {
                return d.FindElement(By.Id("recaptcha-anchor")).GetDomAttribute("aria-checked") == "true";
            }
            finally
            {
                d.SwitchTo().DefaultContent();
            }
        });
    }
}
