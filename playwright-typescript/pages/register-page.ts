import type { Page } from '@playwright/test';
import type { Customer } from '../customer';

export class RegisterPage {
  constructor(private readonly page: Page) {}

  async register(customer: Customer) {
    await this.page.goto('register.htm');
    await this.page.locator('[id="customer.firstName"]').fill(customer.firstName);
    await this.page.locator('[id="customer.lastName"]').fill(customer.lastName);
    await this.page.locator('[id="customer.address.street"]').fill(customer.street);
    await this.page.locator('[id="customer.address.city"]').fill(customer.city);
    await this.page.locator('[id="customer.address.state"]').fill(customer.state);
    await this.page.locator('[id="customer.address.zipCode"]').fill(customer.zipCode);
    await this.page.locator('[id="customer.ssn"]').fill(customer.ssn);
    await this.page.locator('[id="customer.username"]').fill(customer.username);
    await this.page.locator('[id="customer.password"]').fill(customer.password);
    await this.page.locator('#repeatedPassword').fill(customer.password);
    await this.page.getByRole('button', { name: 'Register' }).click();
    await this.page.getByRole('link', { name: 'Log Out' }).waitFor();
  }
}