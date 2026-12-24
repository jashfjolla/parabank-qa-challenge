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

test('Test1: transfer a valid amount', async () => {
  const balanceA = await accountsPage.getBalance(accountA);
  const balanceB = await accountsPage.getBalance(accountB);

  await transferPage.transfer('10.55', accountA, accountB);

  await expect(transferPage.message).toContainText('$10.55 has been transferred');
  expect(await accountsPage.getBalance(accountA)).toBeCloseTo(balanceA - 10.55, 2);
  expect(await accountsPage.getBalance(accountB)).toBeCloseTo(balanceB + 10.55, 2);
});