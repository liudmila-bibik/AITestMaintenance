using PlaywrightSite.Tests.Core;
using PlaywrightSite.Tests.Pages;

namespace PlaywrightSite.Tests.Tests;

public class MainPageTests : TestBase
{
    [Test]
    public void MainPage_ShouldDisplayNavigationButtons_Docs_Api_Community()
    {
        var mainPage = new MainPage(Driver)
            .Open();

        Assert.That(mainPage.IsDocsButtonDisplayed(), Is.True, "Docs button should be displayed.");
        Assert.That(mainPage.IsApiButtonDisplayed(), Is.True, "API button should be displayed.");
        Assert.That(mainPage.IsCommunityButtonDisplayed(), Is.True, "Community button should be displayed.");
    }
}
