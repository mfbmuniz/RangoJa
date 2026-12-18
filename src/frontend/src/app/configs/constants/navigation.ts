export interface NavigationItem {
  label: string;
  route: string;
  roles?: string[];
}
const managers = ['ADMIN', 'DEV', 'TECHSUPPORT', 'RESTAURANTOWNER', 'RESTAURANTEMPLOYEE'];
export const NAVIGATION: NavigationItem[] = [
  { label: 'Visão geral', route: '/app' },
  {
    label: 'Criar pedido',
    route: '/app/orders/new',
    roles: ['CLIENT', 'RESTAURANTOWNER', 'RESTAURANTEMPLOYEE'],
  },
  { label: 'Restaurantes', route: '/app/restaurants', roles: managers },
  { label: 'Cardápios e itens', route: '/app/restaurant-workspace', roles: managers },
  { label: 'Estoque', route: '/app/inventory', roles: managers },
  { label: 'Receitas', route: '/app/recipes', roles: managers },
  { label: 'Customizações', route: '/app/customizations', roles: managers },
  { label: 'Proprietários', route: '/app/owners', roles: ['ADMIN'] },
  { label: 'Funcionários', route: '/app/employees', roles: ['RESTAURANTOWNER'] },
  {
    label: 'Pedidos do restaurante',
    route: '/app/orders/restaurant',
    roles: ['RESTAURANTOWNER', 'RESTAURANTEMPLOYEE'],
  },
  { label: 'Meus pedidos', route: '/app/orders/mine', roles: ['CLIENT'] },
  { label: 'Usuários', route: '/app/users', roles: ['ADMIN'] },
  { label: 'Configurações', route: '/app/settings', roles: ['ADMIN', 'DEV'] },
  { label: 'Meu perfil', route: '/app/profile' },
  { label: 'Minhas preferências', route: '/app/preferences', roles: ['CLIENT'] },
  { label: 'Falar com suporte', route: '/app/support', roles: ['CLIENT'] },
];
