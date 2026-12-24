\# ParaBank QA Challenge



Manual and automated tests for the \*\*Transfer Funds\*\* feature of Parabank.



\- `docs`: manual test cases, bug reports and test results

\- `selenium-csharp`: automated tests with Selenium, C#



\## Automated tests



| Test | Type | Checks | Manual test case |

|---|---|---|---|

| Test1 | UI | A transfer updates both balances | TC01 |

| Test2 | UI | The transfer appears in the history of both accounts | TC02 |

| Test3 | UI | Transfer Funds requires login | TC11 |

| Test4 | API | `POST /transfer` updates both balances | TC01, through the API |



\## How to run



You need the .NET SDK and Google Chrome.



```

cd selenium-csharp

dotnet test

```



\## Approach



\- \*\*Page Object Model:\*\* the page classes contain the locators and actions, the tests contain the checks.

\- \*\*Test data:\*\* ParaBank is a shared site, so every test registers a new customer with a unique username and opens its own accounts.

\- \*\*API test:\*\* the API has no endpoint for registration, so the customer is created through the UI. The transfer is sent directly to the API.

