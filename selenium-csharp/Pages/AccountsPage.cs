using System.Globalization;
using OpenQA.Selenium;

namespace ParaBank.SeleniumTests.Pages;

public class AccountsPage(IWebDriver driver) : BasePage(driver)
{
    public string GetFirstAccount()
    {
        GoTo("overview.htm");
        return Find(By.CssSelector("#accountTable tbody a")).Text;
    }

    public string OpenNewAccount(string fromAccount)
    {
        GoTo("openaccount.htm");
        SelectAccount("fromAccountId", fromAccount);
        Find(By.CssSelector("#openAccountForm input.button")).Click();
        return Find(By.Id("newAccountId")).Text;
    }

    public decimal GetBalance(string account)
    {
        GoTo("overview.htm");
        var balance = Find(By.XPath($"//tr[td/a[text()='{account}']]/td[2]")).Text;
        return decimal.Parse(balance.Replace("$", ""), CultureInfo.InvariantCulture);
    }

    public string GetLastTransaction(string account)
    {
        GoTo($"activity.htm?id={account}");
        return Find(By.CssSelector("#transactionTable tbody tr:last-child")).Text;
    }
}