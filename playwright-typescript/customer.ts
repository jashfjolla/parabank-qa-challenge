export function createCustomer() {
  return {
    firstName: 'Fjolla',
    lastName: 'Testing',
    street: 'Test Street 1',
    city: 'Skopje',
    state: 'MK',
    zipCode: '1000',
    ssn: '123456789',
    username: `qa_${crypto.randomUUID().slice(0, 8)}`,
    password: 'Test1234',
  };
}

export type Customer = ReturnType<typeof createCustomer>;