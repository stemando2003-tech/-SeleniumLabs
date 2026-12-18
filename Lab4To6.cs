using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

[TestFixture]
public class Lab4To6 : BrowserTest
{
    private IAlert Alert()
    {
        return wait.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        });
    }

    [Test, Category("Lab4")]
    public void Test10_Alerts()
    {
        Open("/alerts");
        Click("#alertButton");
        Assert.That(Alert().Text, Is.EqualTo("You clicked a button"));
        Alert().Accept();
        Click("#timerAlertButton");
        Assert.That(Alert().Text, Is.EqualTo("This alert appeared after 5 seconds"));
        Alert().Accept();
        Click("#confirmButton");
        Assert.That(Alert().Text, Is.EqualTo("Do you confirm action?"));
        Alert().Dismiss();
        Assert.That(Find("#confirmResult").Text, Does.Contain("Cancel"));
        Click("#promtButton");
        Alert().SendKeys("Aleksandr");
        Alert().Accept();
        Assert.That(Find("#promptResult").Text, Does.Contain("Aleksandr"));
    }

    [Test, Category("Lab4")]
    public void Test11_Frames()
    {
        Open("/frames");
        foreach (var id in new[] { "frame1", "frame2" })
        {
            driver.SwitchTo().Frame(Find("#" + id));
            Assert.That(Find("#sampleHeading").Text, Is.EqualTo("This is a sample page"));
            driver.SwitchTo().DefaultContent();
        }
    }

    [Test, Category("Lab4")]
    public void Test12_NestedFrames()
    {
        Open("/nestedframes");
        driver.SwitchTo().Frame(Find("#frame1"));
        driver.SwitchTo().Frame(Find("iframe"));
        Assert.That(Find("body").Text, Does.Contain("Child Iframe"));
        driver.SwitchTo().ParentFrame();
        Assert.That(Find("body").Text, Does.Contain("Parent frame"));
    }

    [Test, Category("Lab5")]
    public void Test13_ModalDialogs()
    {
        Open("/modal-dialogs");
        Click("#showSmallModal");
        Assert.That(Find("#example-modal-sizes-title-sm").Text, Is.EqualTo("Small Modal"));
        Assert.That(Find(".modal-body").Text, Is.EqualTo("This is a small modal. It has very less content"));
        Click("#closeSmallModal");
    }

    [Test, Category("Lab5")]
    public void Test14_Accordian()
    {
        Open("/accordian");
        var sections = new[] { "What is Lorem Ipsum?", "Where does it come from?", "Why do we use it?" };
        for (var index = 0; index < sections.Length; index++)
        {
            var item = $".accordion-item:nth-child({index + 1})";
            var heading = item + " .accordion-button";
            Assert.That(Find(heading).Text, Is.EqualTo(sections[index]));
            if (Find(heading).GetDomAttribute("aria-expanded") == "false")
                Click(heading);

            Assert.That(wait.Until(d =>
            {
                var element = d.FindElement(By.CssSelector(item + " .accordion-body"));
                return element.Displayed && element.Text.Length > 0;
            }));
        }
    }

    [Test, Category("Lab5")]
    public void Test15_AutoComplete()
    {
        Open("/auto-complete");
        foreach (var color in new[] { "Black", "Red", "Magenta" })
            EnterChoice("#autoCompleteMultipleInput", color);

        var selectedColors = driver.FindElements(By.CssSelector(
            "#autoCompleteMultipleContainer .auto-complete__multi-value__label")).Select(label => label.Text);
        Assert.That(selectedColors, Is.EqualTo(new[] { "Black", "Red", "Magenta" }));

        const string singleValue = "#autoCompleteSingleContainer .auto-complete__single-value";
        EnterChoice("#autoCompleteSingleInput", "Black");
        Assert.That(Find(singleValue).Text, Is.EqualTo("Black"));
        EnterChoice("#autoCompleteSingleInput", "Red");
        Assert.That(Find(singleValue).Text, Is.EqualTo("Red"));
    }

    [Test, Category("Lab6")]
    public void Test16_DatePicker()
    {
        Open("/date-picker");
        Click("#datePickerMonthYearInput");
        new SelectElement(Find(".react-datepicker__year-select")).SelectByText("2023");
        new SelectElement(Find(".react-datepicker__month-select")).SelectByText("December");
        Click(".react-datepicker__day--001:not(.react-datepicker__day--outside-month)");
        Assert.That(Find("#datePickerMonthYearInput").GetDomProperty("value"), Is.EqualTo("12/01/2023"));

        Click("#dateAndTimePickerInput");
        Click(".react-datepicker__year-read-view");
        while (driver.FindElements(By.XPath(
                   "//*[contains(@class,'react-datepicker__year-option') and normalize-space()='2022']")).Count == 0)
        {
            Click(".react-datepicker__navigation--years-previous");
        }
        driver.FindElement(By.XPath(
            "//*[contains(@class,'react-datepicker__year-option') and normalize-space()='2022']")).Click();
        Click(".react-datepicker__month-read-view");
        driver.FindElement(By.XPath(
            "//*[contains(@class,'react-datepicker__month-option') and normalize-space()='November']")).Click();
        Click(".react-datepicker__day--002:not(.react-datepicker__day--outside-month)");
        var time = driver.FindElement(By.XPath("//li[normalize-space()='20:00']"));
        Scroll(time);
        time.Click();
        var selected = Find("#dateAndTimePickerInput").GetDomProperty("value");
        Assert.That(selected, Does.StartWith("November 2, 2022"));
        Assert.That(selected, Does.Contain("8:00 PM").Or.Contain("20:00"));
    }

    [Test, Category("Lab6")]
    public void Test17_Slider()
    {
        Open("/slider");
        var slider = Find("input[type='range']");
        Scroll(slider);
        slider.SendKeys(Keys.Home);
        for (var i = 0; i < 50; i++)
            slider.SendKeys(Keys.ArrowRight);
        Assert.That(Find("#sliderValue").GetDomProperty("value"), Is.EqualTo("50"));
    }

    [Test, Category("Lab6")]
    public void Test18_Tabs()
    {
        Open("/tabs");
        foreach (var tab in new[] { "what", "origin", "use" })
        {
            Click("#demo-tab-" + tab);
            Assert.That(Find("#demo-tabpane-" + tab).Text, Is.Not.Empty);
        }
        Assert.That(Find("#demo-tab-more").GetDomAttribute("aria-disabled"), Is.EqualTo("true"));
    }
}
