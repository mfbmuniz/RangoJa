import { contactRequests } from './contacts-value';
describe('contactRequests', () => {
  it('sends only writable contact fields even when a response contains audit data', () => {
    const address = {
      id: 99,
      createdAt: '2026-12-16',
      cityId: 1,
      street: 'Rua',
      number: '1',
      neighborhood: 'Centro',
      postalCode: '89140000',
    };
    const value = contactRequests([address], []);
    expect(value.addresses[0]).not.toHaveProperty('id');
    expect(value.addresses[0]).not.toHaveProperty('createdAt');
    expect(value.addresses[0].cityId).toBe(1);
  });
});
