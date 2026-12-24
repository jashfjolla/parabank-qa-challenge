using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using ParaBank.SeleniumTests.Pages;
using System.Net;

namespace ParaBank.SeleniumTests.Tests;

public class TransferTests
{
    private IWebDriver driver = null!;
    private AccountsPage accountsPage = null!;
    private TransferPage transferPage = null!;
    private string accountA = "";
    private string accountB = "";

    [SetUp]
    public void SetUp()
    {
        driver = new ChromeDriver();
        accountsPage = new AccountsPage(driver);
        transferPage = new TransferPage(driver);

        new RegisterPage(driver).Register(new Customer());
        accountA = accountsPage.GetFirstAccount();
        accountB = accountsPage.OpenNewAccount(accountA);
    }

    [TearDown]
    public void TearDown() => driver?.Dispose();

    [Test]
    public void Test1_TransferAValidAmount()
    {
        var balanceA = accountsPage.GetBalance(accountA);
        var balanceB = accountsPage.GetBalance(accountB);

        transferPage.Transfer("10.55", accountA, accountB);

        Assert.That(transferPage.Message, Does.Contain("$10.55 has been transferred"));
        Assert.That(accountsPage.GetBalance(accountA), Is.EqualTo(balanceA - 10.55m));
        Assert.That(accountsPage.GetBalance(accountB), Is.EqualTo(balanceB + 10.55m));
    }

    [Test]
    public void Test2_TransferAppearsInHistoryOfBothAccounts()
    {
        transferPage.Transfer("10.55", accountA, accountB);

        Assert.That(transferPage.Message, Does.Contain("$10.55 has been transferred"));
        Assert.That(accountsPage.GetLastTransaction(accountA), Does.Contain("Funds Transfer Sent").And.Contain("$10.55"));
        Assert.That(accountsPage.GetLastTransaction(accountB), Does.Contain("Funds Transfer Received").And.Contain("$10.55"));
    }

    [Test]
    public void Test3_TransferFundsRequiresLogin()
    {
        transferPage.LogOut();
        transferPage.Open();

        Assert.That(transferPage.HasTransferForm, Is.False);
        Assert.That(transferPage.HasLoginForm, Is.True);
    }

    [Test]
    public async Task Test4_ApiTransferAValidAmount()
    {
        var balanceA = accountsPage.GetBalance(accountA);
        var balanceB = accountsPage.GetBalance(accountB);
        using var client = new HttpClient();

        var response = await client.PostAsync($"{BasePage.BaseUrl}services/bank/transfer?fromAccountId={accountA}&toAccountId={accountB}&amount=10.55", null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await response.Content.ReadAsStringAsync(), Does.Contain("Successfully transferred $10.55"));
        Assert.That(accountsPage.GetBalance(accountA), Is.EqualTo(balanceA - 10.55m));
        Assert.That(accountsPage.GetBalance(accountB), Is.EqualTo(balanceB + 10.55m));
    }
}
