using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ParaBank.SeleniumTests.Pages;

public abstract class BasePage(IWebDriver driver)
{
    public const string BaseUrl = "https://parabank.parasoft.com/parabank/";

    protected void GoTo(string page) => driver.Navigate().GoToUrl(BaseUrl + page);

    protected IWebElement Find(By locator)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        return wait.Until(d => d.FindElements(locator).FirstOrDefault(element => element.Displayed))!;
    }

    protected bool Exists(By locator) => driver.FindElements(locator).Count > 0;

    protected void SelectAccount(string listId, string accountId) =>
        Find(By.CssSelector($"#{listId} option[value='{accountId}']")).Click();
}