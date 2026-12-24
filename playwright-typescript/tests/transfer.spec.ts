import { expect, test } from '@playwright/test';
import { createCustomer } from '../customer';
import { AccountsPage } from '../pages/accounts-page';
import { RegisterPage } from '../pages/register-page';
import { TransferPage } from '../pages/transfer-page';

let accountsPage: AccountsPage;
let transferPage: TransferPage;
let accountA: string;
let accountB: string;

test.beforeEach(async ({ page }) => {
  accountsPage = new AccountsPage(page);
  transferPage = new TransferPage(page);

  await new RegisterPage(page).register(createCustomer());
  accountA = await accountsPage.getFirstAccount();
  accountB = await accountsPage.openNewAccount(accountA);
});

test('Test1: Transfer a valid amount', async () => {
  const balanceA = await accountsPage.getBalance(accountA);
  const balanceB = await accountsPage.getBalance(accountB);

  await transferPage.transfer('10.55', accountA, accountB);

  await expect(transferPage.message).toContainText('$10.55 has been transferred');
  expect(await accountsPage.getBalance(accountA)).toBeCloseTo(balanceA - 10.55, 2);
  expect(await accountsPage.getBalance(accountB)).toBeCloseTo(balanceB + 10.55, 2);
});

test('Test2: Transfer appears in history of both accounts', async () => {
  await transferPage.transfer('10.55', accountA, accountB);
  await expect(transferPage.message).toContainText('$10.55 has been transferred');

  const transactionA = await accountsPage.getLastTransaction(accountA);
  expect(transactionA).toContain('Funds Transfer Sent');
  expect(transactionA).toContain('$10.55');

  const transactionB = await accountsPage.getLastTransaction(accountB);
  expect(transactionB).toContain('Funds Transfer Received');
  expect(transactionB).toContain('$10.55');
});

test('Test3: Transfer funds requires login', async () => {
  await transferPage.logOut();
  await transferPage.open();

  await expect(transferPage.form).toHaveCount(0);
  await expect(transferPage.loginButton).toBeVisible();
});

test('Test4: API transfer a valid amount', async ({ request }) => {
  const balanceA = await accountsPage.getBalance(accountA);
  const balanceB = await accountsPage.getBalance(accountB);

  const response = await request.post('services/bank/transfer', {
    params: { fromAccountId: accountA, toAccountId: accountB, amount: '10.55' },
  });

  expect(response.status()).toBe(200);
  expect(await response.text()).toContain('Successfully transferred $10.55');
  expect(await accountsPage.getBalance(accountA)).toBeCloseTo(balanceA - 10.55, 2);
  expect(await accountsPage.getBalance(accountB)).toBeCloseTo(balanceB + 10.55, 2);
});