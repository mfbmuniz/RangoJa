import { environment } from '../../../environments/environment';
const base = `${environment.apiBaseUrl}/restaurants`;
export const RESTAURANT_ENDPOINTS = {
  all: base,
  available: `${base}/available`,
  mine: `${base}/my-restaurants`,
  byId: (id: number) => `${base}/${id}`,
  owners: (id: number) => `${base}/${id}/owners`,
  owner: (id: number, userId: number) => `${base}/${id}/owners/${userId}`,
  employees: (id: number) => `${base}/${id}/employees`,
  employee: (id: number, userId: number) => `${base}/${id}/employees/${userId}`,
  newEmployee: (id: number) => `${base}/${id}/employees/new-user`,
  menus: (id: number) => `${base}/${id}/menus`,
  menu: (id: number, menu: number) => `${base}/${id}/menus/${menu}`,
  activeMenu: (id: number) => `${base}/${id}/menus/active`,
  activate: (id: number, menu: number) => `${base}/${id}/menus/${menu}/activate`,
  items: (id: number, menu: number) => `${base}/${id}/menus/${menu}/items`,
  item: (id: number, menu: number, item: number) => `${base}/${id}/menus/${menu}/items/${item}`,
  recipe: (id: number, item: number) => `${base}/${id}/menu-items/${item}/recipe`,
  inventory: (id: number) => `${base}/${id}/inventory`,
  inventoryItem: (id: number, item: number) => `${base}/${id}/inventory/${item}`,
  inventoryOptions: (id: number) => `${base}/${id}/inventory/available-menu-items`,
  products: (id: number) => `${base}/${id}/products`,
  product: (id: number, product: number) => `${base}/${id}/products/${product}`,
  customizations: (id: number, product: number) =>
    `${base}/${id}/products/${product}/available-customizations`,
  customizationTypes: `${environment.apiBaseUrl}/customization-types`,
};
export const REFERENCE_ENDPOINTS = {
  categories: `${environment.apiBaseUrl}/reference-data/categories`,
  units: `${environment.apiBaseUrl}/reference-data/measurement-units`,
  itemTypes: `${environment.apiBaseUrl}/reference-data/menu-item-types`,
  orderStatuses: `${environment.apiBaseUrl}/reference-data/order-statuses`,
};
