import type { Locator, Page } from '@playwright/test';

export class TransferPage {
  readonly message: Locator;
  readonly form: Locator;
  readonly loginButton: Locator;

  constructor(private readonly page: Page) {
    this.message = page.locator('#showResult');
    this.form = page.locator('#transferForm');
    this.loginButton = page.getByRole('button', { name: 'Log In' });
  }

  async open() {
    await this.page.goto('transfer.htm');
  }

  async transfer(amount: string, fromAccount: string, toAccount: string) {
    await this.open();
    await this.page.locator('#amount').fill(amount);
    await this.page.locator('#fromAccountId').selectOption(fromAccount);
    await this.page.locator('#toAccountId').selectOption(toAccount);
    await this.page.getByRole('button', { name: 'Transfer' }).click();
  }

  async logOut() {
    await this.page.getByRole('link', { name: 'Log Out' }).click();
    await this.loginButton.waitFor();
  }
}