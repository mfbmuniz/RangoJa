import { environment } from '../../../environments/environment';
const base = `${environment.apiBaseUrl}/users`;
export const USER_ENDPOINTS = {
  all: base,
  current: `${base}/me`,
  search: `${base}/search`,
  roles: `${base}/roles`,
  permissions: `${base}/permissions`,
  byId: (id: number) => `${base}/${id}`,
  assignRole: (id: number) => `${base}/${id}/roles`,
};
export const LOCATION_ENDPOINTS = {
  countries: `${environment.apiBaseUrl}/location/countries`,
  states: `${environment.apiBaseUrl}/location/states`,
  cities: `${environment.apiBaseUrl}/location/cities`,
};
