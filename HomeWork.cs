using NUnit.Framework;
using OpenQA.Selenium;

[TestFixture]
[Category("Ind1")]
public class IndependentWork : BrowserTest
{
    private const string Site = "https://vkusnoitochka.ru/";
    private const string Brand = "Вкусно";

    private void OpenSite()
    {
        driver.Navigate().GoToUrl(Site);
        wait.Until(d => d.FindElement(By.TagName("body")).Displayed);
    }

    [Test]
    public void MainPageUsesCorrectDomain()
    {
        OpenSite();
        Assert.That(new Uri(driver.Url).Host.Replace("www.", ""), Is.EqualTo(new Uri(Site).Host));
    }

    [Test]
    public void PageHasBrandName()
    {
        OpenSite();
        Assert.That(driver.Title, Does.Contain(Brand).IgnoreCase);
    }

    [Test]
    public void MainPageHasVisibleImages()
    {
        OpenSite();
        Assert.That(wait.Until(d => d.FindElements(By.TagName("img")).Any(image => image.Displayed)));
    }

    [Test]
    public void MainPageHasInternalLinks()
    {
        OpenSite();
        var links = driver.FindElements(By.CssSelector("a[href]"));
        Assert.That(links.Any(link =>
            Uri.TryCreate(link.GetDomProperty("href"), UriKind.Absolute, out var url) &&
            url.Host == new Uri(driver.Url).Host && url.AbsolutePath != "/"));
    }

    [Test]
    public void MainPageUsesHttps()
    {
        OpenSite();
        Assert.That(new Uri(driver.Url).Scheme, Is.EqualTo("https"));
    }
}
