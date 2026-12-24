using OpenQA.Selenium;

namespace ParaBank.SeleniumTests.Pages;

public class TransferPage(IWebDriver driver) : BasePage(driver)
{
    public string Message => Find(By.CssSelector("#showResult p")).Text;
    public bool HasTransferForm => Exists(By.Id("transferForm"));
    public bool HasLoginForm => Exists(By.Name("username"));

    public void Open() => GoTo("transfer.htm");

    public void Transfer(string amount, string fromAccount, string toAccount)
    {
        Open();
        Find(By.Id("amount")).SendKeys(amount);
        SelectAccount("fromAccountId", fromAccount);
        SelectAccount("toAccountId", toAccount);
        Find(By.CssSelector("#transferForm input[type='submit']")).Click();
    }

    public void LogOut()
    {
        Find(By.LinkText("Log Out")).Click();
        Find(By.Name("username"));
    }
}