import type { CreateAddressRequest, CreatePhoneRequest } from './user.models';
export interface ContactsValue {
  addresses: CreateAddressRequest[];
  phones: CreatePhoneRequest[];
}

export function contactRequests(
  addresses: readonly CreateAddressRequest[],
  phones: readonly CreatePhoneRequest[],
): ContactsValue {
  return {
    addresses: addresses.map((address) => ({
      cityId: address.cityId,
      street: address.street,
      number: address.number,
      additionalInfo: address.additionalInfo,
      neighborhood: address.neighborhood,
      postalCode: address.postalCode,
      latitude: address.latitude,
      longitude: address.longitude,
      description: address.description,
    })),
    phones: phones.map((phone) => ({
      number: phone.number,
      type: phone.type,
      description: phone.description,
    })),
  };
}
