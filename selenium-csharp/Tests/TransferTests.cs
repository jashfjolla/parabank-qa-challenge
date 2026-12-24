using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using ParaBank.SeleniumTests.Pages;

namespace ParaBank.SeleniumTests.Tests;

public class TransferTests
{
    private IWebDriver _driver = null!;
    private AccountsPage _accountsPage = null!;
    private TransferPage _transferPage = null!;
    private string _accountA = "";
    private string _accountB = "";

    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _accountsPage = new AccountsPage(_driver);
        _transferPage = new TransferPage(_driver);

        new RegisterPage(_driver).Register(new Customer());
        _accountA = _accountsPage.GetFirstAccount();
        _accountB = _accountsPage.OpenNewAccount(_accountA);
    }

    [TearDown]
    public void TearDown() => _driver?.Dispose();

    [Test]
    public void TC01_TransferAValidAmount()
    {
        var balanceA = _accountsPage.GetBalance(_accountA);
        var balanceB = _accountsPage.GetBalance(_accountB);

        _transferPage.Transfer("10.55", _accountA, _accountB);

        Assert.That(_transferPage.Message, Does.Contain("$10.55 has been transferred"));
        Assert.That(_accountsPage.GetBalance(_accountA), Is.EqualTo(balanceA - 10.55m));
        Assert.That(_accountsPage.GetBalance(_accountB), Is.EqualTo(balanceB + 10.55m));
    }

    [Test]
    public void TC02_TransferAppearsInHistoryOfBothAccounts()
    {
        _transferPage.Transfer("10.55", _accountA, _accountB);

        Assert.That(_transferPage.Message, Does.Contain("$10.55 has been transferred"));
        Assert.That(_accountsPage.GetLastTransaction(_accountA), Does.Contain("Funds Transfer Sent").And.Contain("$10.55"));
        Assert.That(_accountsPage.GetLastTransaction(_accountB), Does.Contain("Funds Transfer Received").And.Contain("$10.55"));
    }

    [Test]
    public void TC03_TransferFundsRequiresLogin()
    {
        _transferPage.LogOut();
        _transferPage.Open();

        Assert.That(_transferPage.HasTransferForm, Is.False);
        Assert.That(_transferPage.HasLoginForm, Is.True);
    }
}