using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

[TestFixture]
public class Lab1To3 : BrowserTest
{
    [Test, Category("Lab1")]
    public void Test01_TextBox()
    {
        Open("/text-box");
        Find("#userName").SendKeys("Aleksandr Dingis");
        Find("#userEmail").SendKeys("sasha@dingis.ru");
        Find("#currentAddress").SendKeys("Lenina 10");
        Find("#permanentAddress").SendKeys("Mira 5");
        Click("#submit");

        var output = Find("#output").Text;
        foreach (var value in new[] { "Aleksandr Dingis", "sasha@dingis.ru", "Lenina 10", "Mira 5" })
            Assert.That(output, Does.Contain(value));
    }

    [Test, Category("Lab1")]
    public void Test02_CheckBox()
    {
        Open("/checkbox");
        foreach (var branch in new[] { "Home", "Desktop", "Documents", "WorkSpace", "Office", "Downloads" })
            SetBranchExpanded(branch, true);

        foreach (var name in new[] { "Notes", "Veu", "Private" })
        {
            var selector = $"[role='checkbox'][aria-label='Select {name}']";
            Click(selector);
            wait.Until(d => d.FindElement(By.CssSelector(selector)).GetDomAttribute("aria-checked") == "true");
        }

        var result = Find("#result").Text;
        foreach (var name in new[] { "notes", "veu", "private" })
            Assert.That(result, Does.Contain(name));

        SetBranchExpanded("Home", false);
        Assert.That(driver.FindElements(By.CssSelector("[role='treeitem']")).Count, Is.EqualTo(1));
    }

    private void SetBranchExpanded(string name, bool expanded)
    {
        var branch = By.CssSelector($"[role='treeitem']:has(> [aria-label='Select {name}'])");
        var expected = expanded ? "true" : "false";
        wait.Until(d =>
        {
            var node = d.FindElement(branch);
            if (node.GetDomAttribute("aria-expanded") == expected)
                return true;

            var toggle = node.FindElement(By.CssSelector(".rc-tree-switcher"));
            Scroll(toggle);
            toggle.Click();
            return false;
        });
    }

    [Test, Category("Lab1")]
    public void Test03_RadioButton()
    {
        Open("/radio-button");
        try
        {
            SelectRadio("#yesRadio", "Yes");
        }
        catch (WebDriverTimeoutException)
        {
            TestContext.Progress.WriteLine("Radio selection did not update. Reloading the practice page once.");
            Open("/radio-button");
            SelectRadio("#yesRadio", "Yes");
        }

        SelectRadio("#impressiveRadio", "Impressive");
        Assert.That(Find("#noRadio").Enabled, Is.False);
    }

    private void SelectRadio(string selector, string expectedText)
    {
        Click(selector);
        wait.Until(d => d.FindElements(By.CssSelector(".text-success"))
            .Any(result => result.Displayed && result.Text == expectedText));
        Assert.That(Find(selector).Selected, Is.True);
    }

    [Test, Category("Lab2")]
    public void Test04_Buttons()
    {
        Open("/buttons");
        CheckClickMessage("dynamicClickMessage", "You have done a dynamic click", () =>
        {
            var button = wait.Until(d => d.FindElement(By.XPath("//button[normalize-space()='Click Me']")));
            Scroll(button);
            button.Click();
        });
        CheckClickMessage("doubleClickMessage", "You have done a double click", () =>
        {
            var button = Find("#doubleClickBtn");
            Scroll(button);
            new Actions(driver).MoveToElement(button).DoubleClick().Perform();
        });
        CheckClickMessage("rightClickMessage", "You have done a right click", () =>
        {
            var button = Find("#rightClickBtn");
            Scroll(button);
            new Actions(driver).MoveToElement(button).ContextClick().Perform();
        });
    }

    private void CheckClickMessage(string id, string expected, Action click)
    {
        PerformAndWait(click, d => d.FindElement(By.Id(id)).Displayed,
            $"Expected the click message '{id}' to appear.");
        Assert.That(Find("#" + id).Text, Is.EqualTo(expected));
    }

    [Test, Category("Lab2")]
    public void Test05_Links()
    {
        Open("/links");
        CheckNewWindow(() => Click("#simpleLink"), Demo);
        Click("#moved");
        var response = wait.Until(d =>
        {
            var message = d.FindElement(By.Id("linkResponse")).Text;
            return message.Contains("301") ? message : null;
        });
        Assert.That(response, Does.Contain("Moved Permanently"));
    }

    [Test, Category("Lab2")]
    public void Test06_Upload()
    {
        Open("/upload-download");
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
        File.WriteAllText(path, "Selenium upload test");
        try
        {
            var upload = Find("#uploadFile");
            upload.SendKeys(path);
            var browserPath = @"C:\fakepath\" + Path.GetFileName(path);
            Assert.That(Find("#uploadedFilePath").Text, Does.EndWith(Path.GetFileName(path)));
            Assert.That(upload.GetDomProperty("value"), Is.EqualTo(browserPath));
            Assert.That(Find("#uploadedFilePath").Text, Is.EqualTo(browserPath));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test, Category("Lab3")]
    public void Test07_DynamicProperties()
    {
        Open("/dynamic-properties");
        var color = Find("#colorChange").GetCssValue("color");
        Assert.That(wait.Until(d => d.FindElement(By.Id("colorChange")).GetCssValue("color") != color));
        Open("/dynamic-properties");
        Assert.That(wait.Until(d => d.FindElement(By.Id("visibleAfter")).Displayed));
    }

    [Test, Category("Lab3")]
    public void Test08_PracticeForm()
    {
        Open("/automation-practice-form");
        Find("#firstName").SendKeys("Aleksandr");
        Find("#lastName").SendKeys("Dingis");
        Find("#userEmail").SendKeys("sasha@dingis.ru");
        Click("label[for='gender-radio-1']");
        Find("#userNumber").SendKeys("9123456789");
        Click("#dateOfBirthInput");
        new SelectElement(Find(".react-datepicker__year-select")).SelectByText("2003");
        new SelectElement(Find(".react-datepicker__month-select")).SelectByText("May");
        Click(".react-datepicker__day--015:not(.react-datepicker__day--outside-month)");
        EnterChoice("#subjectsInput", "Maths");
        EnterChoice("#subjectsInput", "English");
        EnterChoice("#subjectsInput", "Physics");
        Click("label[for='hobbies-checkbox-1']");
        Find("#currentAddress").SendKeys("Lenina 10");
        EnterChoice("#state input", "NCR");
        EnterChoice("#city input", "Delhi");
        Click("#submit");

        wait.Until(d => d.FindElement(By.CssSelector(".modal-content")).Displayed);
        var result = Find(".modal-content").Text;
        foreach (var value in new[] { "Aleksandr Dingis", "sasha@dingis.ru", "Male", "9123456789",
                     "15 May,2003", "Maths", "English", "Physics", "Sports", "Lenina 10", "NCR Delhi" })
            Assert.That(result, Does.Contain(value));

        Click("#closeLargeModal");
    }

    [Test, Category("Lab3")]
    public void Test09_BrowserWindows()
    {
        Open("/browser-windows");
        CheckNewWindow(() => Click("#tabButton"), Demo + "/sample");
        CheckNewWindow(() => Click("#windowButton"), Demo + "/sample");
    }
}
