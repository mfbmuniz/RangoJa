# RangoJá — Modelo relacional consolidado

**38 tabelas de negócio.** Tipos apresentados em C#; `?` significa opcional.

![Modelo relacional RangoJá](../images/modelo-relacional.svg)

## Ordem de criação e de carga inicial

As tabelas de cada nível dependem apenas de níveis anteriores. A migration do EF Core deve ser conferida; os seeds seguem essa ordem.

1. `AntiFraudAnalyses`, `Categories`, `Countries`, `Coupons`, `FreightCharges`, `GlobalConfigurations`, `OrderStatuses`, `PaymentProviders`, `PaymentReceipts`, `Permissions`, `Phones`, `Restaurants`, `Roles`, `SalesChannels`, `Users`
2. `Orders`, `PermissionRoles`, `RestaurantCategories`, `RestaurantEmployees`, `RestaurantInventory`, `RestaurantMenus`, `RestaurantOwners`, `RestaurantPhones`, `States`, `UserConfigurations`, `UserPhones`, `UserRoles`, `UserTokens`
3. `Cities`, `Payments`, `RestaurantMenuItems`
4. `Addresses`, `OrderItems`, `RecipeItems`
5. `Deliveries`, `OrderItemComponents`, `RestaurantAddresses`, `UserAddresses`

## Dicionário de dados

### Identity and access

#### Permissions

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Code | string |  |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Roles

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### PermissionRoles

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RoleId | long | FK → Roles.Id |
| PermissionId | long | FK → Permissions.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Users

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Email | string |  |
| PasswordHash | string |  |
| UserStatus | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### UserRoles

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| RoleId | long | FK → Roles.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### UserConfigurations

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| Key | string |  |
| Value | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### UserTokens

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| TokenHash | string |  |
| TokenType | enum |  |
| ExpiresAt | DateTime |  |
| UsedAt | DateTime? |  |
| RevokedAt | DateTime? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

### Location and contact

#### Countries

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Acronym | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### States

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| CountryId | long | FK → Countries.Id |
| Name | string |  |
| Acronym | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Cities

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| StateId | long | FK → States.Id |
| Name | string |  |
| Acronym | string? |  |
| IBGE | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Addresses

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| CityId | long | FK → Cities.Id |
| Street | string |  |
| Number | string |  |
| AdditionalInfo | string? |  |
| Neighborhood | string |  |
| PostalCode | string |  |
| Latitude | double? |  |
| Longitude | double? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Phones

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Number | string |  |
| Type | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### UserAddresses

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| AddressId | long | FK → Addresses.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### UserPhones

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| PhoneId | long | FK → Phones.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

### Restaurants and catalog

#### Restaurants

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| RestaurantStatus | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantOwners

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| UserId | long | FK → Users.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantEmployees

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| UserId | long | FK → Users.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantAddresses

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| AddressId | long | FK → Addresses.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantPhones

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| PhoneId | long | FK → Phones.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Categories

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantCategories

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| CategoryId | long | FK → Categories.Id |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantMenus

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| Name | string |  |
| StartMenuDate | DateTime? |  |
| EndMenuDate | DateTime? |  |
| MenuStatus | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantInventory

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantId | long | FK → Restaurants.Id |
| Name | string |  |
| CurrentQuantity | decimal |  |
| MinimumQuantity | decimal |  |
| ReservedQuantity | decimal |  |
| MeasurementUnit | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RestaurantMenuItems

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| RestaurantMenuId | long | FK → RestaurantMenus.Id |
| CategoryId | long | FK → Categories.Id |
| InventoryId | long? | FK → RestaurantInventory.Id |
| Name | string |  |
| Price | decimal |  |
| PreparationTimeMinutes | int |  |
| IsAvailable | bool |  |
| NutritionalInformation | string? |  |
| ShowOnMenuInitialPage | bool |  |
| ActiveItem | bool |  |
| Type | enum |  |
| CustomizationType | enum? |  |
| Ingredients | string? |  |
| Description | string |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### RecipeItems

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| MenuItemId | long | FK → RestaurantMenuItems.Id |
| IngredientItemId | long | FK → RestaurantMenuItems.Id |
| Quantity | decimal |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

### Orders and delivery

#### GlobalConfigurations

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| ServiceTax | decimal |  |
| MaxDeliveryRadius | decimal |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### SalesChannels

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### OrderStatuses

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Coupons

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Code | string |  |
| Name | string |  |
| DiscountType | enum |  |
| DiscountValue | decimal |  |
| MinimumOrderValue | decimal? |  |
| MaximumDiscountValue | decimal? |  |
| StartDate | DateTime? |  |
| EndDate | DateTime? |  |
| IsActive | bool |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Orders

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| UserId | long | FK → Users.Id |
| RestaurantId | long | FK → Restaurants.Id |
| SalesChannelId | long | FK → SalesChannels.Id |
| OrderStatusId | long | FK → OrderStatuses.Id |
| OrderUniqueIdentifier | string |  |
| OrderDate | DateTime |  |
| Subtotal | decimal |  |
| ServiceTax | decimal |  |
| ServiceAttendanceFee | decimal |  |
| DiscountValue | decimal |  |
| TotalPrice | decimal |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### OrderItems

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| OrderId | long | FK → Orders.Id |
| RestaurantMenuItemId | long | FK → RestaurantMenuItems.Id |
| Quantity | int |  |
| UnitPrice | decimal |  |
| Subtotal | decimal |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### OrderItemComponents

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| OrderItemId | long | FK → OrderItems.Id |
| RestaurantMenuItemId | long | FK → RestaurantMenuItems.Id |
| Quantity | decimal |  |
| UnitPrice | decimal |  |
| Subtotal | decimal |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### FreightCharges

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| TaxName | string |  |
| BaseValue | decimal |  |
| DeliveryRadius | decimal |  |
| DeliveryType | enum |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Deliveries

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| OrderId | long | FK → Orders.Id · UNIQUE |
| DeliveryBoyId | long? | FK → Users.Id |
| FreightChargeId | long | FK → FreightCharges.Id |
| OriginAddressId | long | FK → Addresses.Id |
| DestinationAddressId | long | FK → Addresses.Id |
| FreightValue | decimal |  |
| DistanceKm | decimal? |  |
| EstimatedDeliveryMinutes | int? |  |
| DeliveryDate | DateTime? |  |
| DeliveryStatus | enum |  |
| IsAuthorized | bool |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

### Payments

#### PaymentProviders

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Name | string |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### AntiFraudAnalyses

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| Result | enum |  |
| Score | decimal |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### PaymentReceipts

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| ReceiptCode | string |  |
| ReceiptURL | string? |  |
| IssuedAt | DateTime |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

#### Payments

| Campo | Tipo C# | Restrição |
|---|---|---|
| Id | long | PK |
| OrderId | long | FK → Orders.Id · UNIQUE |
| PaymentProviderId | long | FK → PaymentProviders.Id |
| AntiFraudAnalysisId | long? | FK → AntiFraudAnalyses.Id · UNIQUE |
| PaymentReceiptId | long? | FK → PaymentReceipts.Id · UNIQUE |
| Value | decimal |  |
| PaymentDate | DateTime? |  |
| Status | enum |  |
| Observations | string? |  |
| Description | string? |  |
| CreatedAt | DateTime |  |
| ModifiedAt | DateTime? |  |
| DeletedAt | DateTime? |  |

## Restrições e decisões de implementação

- Todas as tabelas de negócio: Id próprio, auditoria UTC, exclusão lógica padrão e exclusão física explícita conforme integridade referencial.
- Índices únicos para Email, Permission.Code, Role.Name, Coupon.Code e OrderUniqueIdentifier; identificador do pedido não reutilizado entre registros existentes, inclusive excluídos logicamente.
- Pares ativos únicos nas tabelas associativas e (UserId, Key) nas configurações; no máximo um menu ativo por restaurante e uma configuração global vigente.
- Estoque compartilhado: RestaurantInventory pertence ao restaurante; vários itens de cardápios diferentes podem apontar para o mesmo InventoryId. Itens preparados a partir de receita podem ter InventoryId nulo. Não duplicar baixa de produto e ingredientes.
- RecipeItems: duas FKs ao catálogo, quantidades positivas, mesma unidade do estoque, sem ciclos e com ingredientes do mesmo cardápio.
- OrderItemComponents: preservar composição efetiva e preço aplicado; componentes da receita inclusos no preço base não são cobrados novamente.
- Reserva alternativa C: reservar durante pagamento, liberar na recusa ou cancelamento, revalidar na tentativa seguinte, baixar após aprovação. Operações concorrentes devem ser protegidas por transação.
- Payments: no máximo um por pedido; atualizar tentativa recusada, impedir novo pagamento após aprovação. Delivery: no máximo uma por pedido, autorização somente após aprovação. Balcão/retirada sem entrega.
- Pedidos: subtotal + taxa de serviço + taxa de atendimento + frete − desconto. Valores históricos não são recalculados a partir do catálogo.
- Cupons sem FK em Orders; preservar DiscountValue. Faixas progressivas, carrinho, notificações e histórico de status ficam para entregas seguintes.
- Ajustes técnicos de modelagem nesta versão: estoque com FK invertida para viabilizar compartilhamento; ServiceAttendanceFee explícita para RF04; nomes de tabelas no plural. Para retirada, o frete é zero e não exige registro em Deliveries.
- Limitações a tratar na implementação: cópia histórica de endereços/nomes quando necessário, recuperação de reservas interrompidas, regras de unicidade após exclusão física e valores monetários exatos no SQLite.
