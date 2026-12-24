using OpenQA.Selenium;

namespace ParaBank.SeleniumTests.Pages;

public class RegisterPage(IWebDriver driver) : BasePage(driver)
{
    public void Register(Customer customer)
    {
        GoTo("register.htm");
        Find(By.Id("customer.firstName")).SendKeys(customer.FirstName);
        Find(By.Id("customer.lastName")).SendKeys(customer.LastName);
        Find(By.Id("customer.address.street")).SendKeys(customer.Street);
        Find(By.Id("customer.address.city")).SendKeys(customer.City);
        Find(By.Id("customer.address.state")).SendKeys(customer.State);
        Find(By.Id("customer.address.zipCode")).SendKeys(customer.ZipCode);
        Find(By.Id("customer.ssn")).SendKeys(customer.Ssn);
        Find(By.Id("customer.username")).SendKeys(customer.Username);
        Find(By.Id("customer.password")).SendKeys(customer.Password);
        Find(By.Id("repeatedPassword")).SendKeys(customer.Password);
        Find(By.CssSelector("input[value='Register']")).Click();
        Find(By.LinkText("Log Out"));
    }
}