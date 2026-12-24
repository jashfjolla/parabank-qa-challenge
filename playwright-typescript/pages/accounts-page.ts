import type { Page } from '@playwright/test';

export class AccountsPage {
  constructor(private readonly page: Page) {}

  async getFirstAccount() {
    await this.page.goto('overview.htm');
    return this.page.locator('#accountTable tbody a').first().innerText();
  }

  async openNewAccount(fromAccount: string) {
    await this.page.goto('openaccount.htm');
    await this.page.locator('#fromAccountId').selectOption(fromAccount);
    await this.page.getByRole('button', { name: 'Open New Account' }).click();
    await this.page.locator('#newAccountId').waitFor();
    return this.page.locator('#newAccountId').innerText();
  }

  async getBalance(account: string) {
    await this.page.goto('overview.htm');
    const row = this.page.locator('#accountTable tbody tr', { hasText: account });
    const balance = await row.locator('td').nth(1).innerText();
    return Number(balance.replace('$', ''));
  }

  async getLastTransaction(account: string) {
    await this.page.goto(`activity.htm?id=${account}`);
    return this.page.locator('#transactionTable tbody tr').last().innerText();
  }
}