# Relatório de implementação — RangoJá

## Situação
Implementação parcialmente concluída. Este relatório registra o estado efetivo e não representa aprovação dos critérios pendentes. As 38 entidades, configurações, repositories, contratos básicos, migration e dados iniciais foram criados. Os padrões GoF, regras de negócio, autenticação, endpoints e projetos de testes não foram implementados.

## Arquitetura
A solution em `src/backend` mantém Domain, Contracts, Core, Infrastructure, API, App e projetos de testes. Domain contém entidades e enums; Contracts contém contratos; Core define interfaces; Infrastructure contém EF Core, SQLite, repositories, migrations e seeds; API e App preservam endpoints e composition root. `HealthTest` é independente de `BaseEntity`.

## Entidades e mapeamento
`BaseEntity` contém Id, Description, CreatedAt, ModifiedAt e DeletedAt; suas propriedades são herdadas pelas 38 entidades e não existe tabela de base. As navegações estão em `RangoJa.Domain/Entities/Navigations.cs`. A seguir os campos escalares; `?` indica opcionalidade. Cada classe possui configuração própria em `Persistence/Configurations`; a migration é a fonte executável para nomes de tabelas, FKs e índices.

- **Address** — arquivo `RangoJa.Domain/Entities/Address.cs`: `CityId: long`, `Street: string`, `Number: string`, `AdditionalInfo: string?`, `Neighborhood: string`, `PostalCode: string`, `Latitude: double?`, `Longitude: double?`.
- **AntiFraudAnalysis** — arquivo `RangoJa.Domain/Entities/AntiFraudAnalysis.cs`: `Result: AntiFraudResult`, `Score: decimal`, `Observations: string?`.
- **Category** — arquivo `RangoJa.Domain/Entities/Category.cs`: `Name: string`.
- **City** — arquivo `RangoJa.Domain/Entities/City.cs`: `StateId: long`, `Name: string`, `Acronym: string?`, `IBGE: string`.
- **Country** — arquivo `RangoJa.Domain/Entities/Country.cs`: `Name: string`, `Acronym: string`.
- **Coupon** — arquivo `RangoJa.Domain/Entities/Coupon.cs`: `Code: string`, `Name: string`, `DiscountType: DiscountType`, `DiscountValue: decimal`, `MinimumOrderValue: decimal?`, `MaximumDiscountValue: decimal?`, `StartDate: DateTime?`, `EndDate: DateTime?`, `IsActive: bool`.
- **Delivery** — arquivo `RangoJa.Domain/Entities/Delivery.cs`: `OrderId: long`, `DeliveryBoyId: long?`, `FreightChargeId: long`, `OriginAddressId: long`, `DestinationAddressId: long`, `FreightValue: decimal`, `DistanceKm: decimal?`, `EstimatedDeliveryMinutes: int?`, `DeliveryDate: DateTime?`, `DeliveryStatus: DeliveryStatus`, `IsAuthorized: bool`, `Observations: string?`.
- **FreightCharge** — arquivo `RangoJa.Domain/Entities/FreightCharge.cs`: `TaxName: string`, `BaseValue: decimal`, `DeliveryRadius: decimal`, `DeliveryType: DeliveryType`.
- **GlobalConfiguration** — arquivo `RangoJa.Domain/Entities/GlobalConfiguration.cs`: `ServiceTax: decimal`, `MaxDeliveryRadius: decimal`.
- **Order** — arquivo `RangoJa.Domain/Entities/Order.cs`: `UserId: long`, `RestaurantId: long`, `SalesChannelId: long`, `OrderStatusId: long`, `OrderUniqueIdentifier: string`, `OrderDate: DateTime`, `Subtotal: decimal`, `ServiceTax: decimal`, `ServiceAttendanceFee: decimal`, `DiscountValue: decimal`, `TotalPrice: decimal`, `Observations: string?`.
- **OrderItem** — arquivo `RangoJa.Domain/Entities/OrderItem.cs`: `OrderId: long`, `RestaurantMenuItemId: long`, `Quantity: int`, `UnitPrice: decimal`, `Subtotal: decimal`, `Observations: string?`.
- **OrderItemComponent** — arquivo `RangoJa.Domain/Entities/OrderItemComponent.cs`: `OrderItemId: long`, `RestaurantMenuItemId: long`, `Quantity: decimal`, `UnitPrice: decimal`, `Subtotal: decimal`, `Observations: string?`.
- **OrderStatus** — arquivo `RangoJa.Domain/Entities/OrderStatus.cs`: `Name: string`.
- **Payment** — arquivo `RangoJa.Domain/Entities/Payment.cs`: `OrderId: long`, `PaymentProviderId: long`, `AntiFraudAnalysisId: long?`, `PaymentReceiptId: long?`, `Value: decimal`, `PaymentDate: DateTime?`, `Status: PaymentStatus`, `Observations: string?`.
- **PaymentProvider** — arquivo `RangoJa.Domain/Entities/PaymentProvider.cs`: `Name: string`.
- **PaymentReceipt** — arquivo `RangoJa.Domain/Entities/PaymentReceipt.cs`: `ReceiptCode: string`, `ReceiptURL: string?`, `IssuedAt: DateTime`.
- **Permission** — arquivo `RangoJa.Domain/Entities/Permission.cs`: `Code: string`, `Name: string`.
- **PermissionRole** — arquivo `RangoJa.Domain/Entities/PermissionRole.cs`: `RoleId: long`, `PermissionId: long`.
- **Phone** — arquivo `RangoJa.Domain/Entities/Phone.cs`: `Number: string`, `Type: PhoneType`.
- **RecipeItem** — arquivo `RangoJa.Domain/Entities/RecipeItem.cs`: `MenuItemId: long`, `IngredientItemId: long`, `Quantity: decimal`.
- **Restaurant** — arquivo `RangoJa.Domain/Entities/Restaurant.cs`: `Name: string`, `RestaurantStatus: RestaurantStatus`.
- **RestaurantAddress** — arquivo `RangoJa.Domain/Entities/RestaurantAddress.cs`: `RestaurantId: long`, `AddressId: long`.
- **RestaurantCategory** — arquivo `RangoJa.Domain/Entities/RestaurantCategory.cs`: `RestaurantId: long`, `CategoryId: long`.
- **RestaurantEmployee** — arquivo `RangoJa.Domain/Entities/RestaurantEmployee.cs`: `RestaurantId: long`, `UserId: long`.
- **RestaurantInventory** — arquivo `RangoJa.Domain/Entities/RestaurantInventory.cs`: `RestaurantId: long`, `Name: string`, `CurrentQuantity: decimal`, `MinimumQuantity: decimal`, `ReservedQuantity: decimal`, `MeasurementUnit: MeasurementUnit`.
- **RestaurantMenu** — arquivo `RangoJa.Domain/Entities/RestaurantMenu.cs`: `RestaurantId: long`, `Name: string`, `StartMenuDate: DateTime?`, `EndMenuDate: DateTime?`, `MenuStatus: MenuStatus`.
- **RestaurantMenuItem** — arquivo `RangoJa.Domain/Entities/RestaurantMenuItem.cs`: `RestaurantMenuId: long`, `CategoryId: long`, `InventoryId: long?`, `Name: string`, `Price: decimal`, `PreparationTimeMinutes: int`, `IsAvailable: bool`, `NutritionalInformation: string?`, `ShowOnMenuInitialPage: bool`, `ActiveItem: bool`, `Type: MenuItemType`, `CustomizationType: CustomizationType?`, `Ingredients: string?`.
- **RestaurantOwner** — arquivo `RangoJa.Domain/Entities/RestaurantOwner.cs`: `RestaurantId: long`, `UserId: long`.
- **RestaurantPhone** — arquivo `RangoJa.Domain/Entities/RestaurantPhone.cs`: `RestaurantId: long`, `PhoneId: long`.
- **Role** — arquivo `RangoJa.Domain/Entities/Role.cs`: `Name: string`.
- **SalesChannel** — arquivo `RangoJa.Domain/Entities/SalesChannel.cs`: `Name: string`.
- **State** — arquivo `RangoJa.Domain/Entities/State.cs`: `CountryId: long`, `Name: string`, `Acronym: string`.
- **User** — arquivo `RangoJa.Domain/Entities/User.cs`: `Name: string`, `Email: string`, `PasswordHash: string`, `UserStatus: UserStatus`.
- **UserAddress** — arquivo `RangoJa.Domain/Entities/UserAddress.cs`: `UserId: long`, `AddressId: long`.
- **UserConfiguration** — arquivo `RangoJa.Domain/Entities/UserConfiguration.cs`: `UserId: long`, `Key: string`, `Value: string`.
- **UserPhone** — arquivo `RangoJa.Domain/Entities/UserPhone.cs`: `UserId: long`, `PhoneId: long`.
- **UserRole** — arquivo `RangoJa.Domain/Entities/UserRole.cs`: `UserId: long`, `RoleId: long`.
- **UserToken** — arquivo `RangoJa.Domain/Entities/UserToken.cs`: `UserId: long`, `TokenHash: string`, `TokenType: TokenType`, `ExpiresAt: DateTime`, `UsedAt: DateTime?`, `RevokedAt: DateTime?`.

## Enums
Persistidos como inteiros com valores explícitos iniciando em 1. Valores aprovados: UserStatus (Active, Inactive, Blocked); MenuItemType (CustomizationItem, MenuItem, AlcoholicDrink, CommonDrink, StandardItem, SpecialItem); DeliveryType (Motorcycle, Bicycle, Pickup); MeasurementUnit (Unit, Kilogram, Gram, Liter, Milliliter); DiscountType (Percentage, FixedValue, Progressive). Valores técnicos iniciais: PhoneType (Mobile, Landline); RestaurantStatus (Active, Inactive, Suspended); MenuStatus (Activated, Deactivated); CustomizationType (Bread, Protein, Extra, Sauce, SideDish); DeliveryStatus (Pending, InPreparation, OutForDelivery, Delivered, Canceled); PaymentStatus (Pending, Approved, Declined, Canceled); AntiFraudResult (Pending, Approved, Rejected); TokenType (PasswordRecovery).

## Auditoria e exclusão
`RangoJaDbContext` intercepta SaveChanges síncrono e assíncrono: registra UTC na criação, atualização e exclusão lógica; restauração atualiza ModifiedAt. Os filtros globais excluem registros com DeletedAt. `IRepository<T>.GetAllAsync(true)` e `GetByIdAsync(id, true)` incluem excluídos; SoftDelete, Restore e HardDelete são operações separadas. Alterações são acumuladas no mesmo contexto Scoped e exigem `SaveChanges` explícito. As FKs usam Restrict. Consultas históricas com navegações obrigatórias exigem atenção: filtros no principal podem ocultar resultados com Include; uma consulta histórica explícita pode usar IgnoreQueryFilters e filtrar manualmente cada entidade conforme a intenção.

## Fluent API e SQLite
As associações têm Id próprio e índices parciais de unicidade para vínculos vigentes. RecipeItem possui duas referências distintas a RestaurantMenuItem; Delivery possui duas referências a Address. Payment e Delivery têm relação 1:1 com Order; pagamentos ainda usam índices únicos nas FKs opcionais. O índice parcial de RestaurantMenu utiliza MenuStatus=1 e DeletedAt IS NULL. Um índice de expressão na migration limita GlobalConfigurations a um registro vigente; o índice de expressão não é representado no ModelSnapshot e precisa ser preservado em futuras reconstruções de tabela SQLite.

O SQLite armazena decimal como TEXT pelo provider; CAST AS REAL é usado em algumas CHECKs, com possíveis limitações de precisão. Não presumir ordenação, agregação ou comparação financeira exatas no SQLite; adotar estratégia explícita de precisão antes de implementar cálculos. Datas dos seeds são UTC; o SQLite não preserva necessariamente DateTime.Kind ao ler. Email usa collation NOCASE, que não normaliza espaços nem oferece case folding Unicode completo.

## Repositories e contratos
Há IRepository genérico e 38 interfaces e implementações específicas, registradas Scoped. Leituras usam AsNoTracking. Os contratos em Requests e Responses não expõem PasswordHash ou TokenHash nas respostas. Não existem endpoints novos. Os contratos ainda precisam de revisão de cobertura e DataAnnotations antes de serem usados como API pública.

## Migrations
InitialHealthTest foi preservada. `20261214010752_InitialDomainModel` foi gerada por dotnet-ef 11.0.1 e o índice de expressão foi acrescentado à migration gerada. O snapshot foi atualizado. A inicialização chama Database.Migrate antes dos seeds; a conexão Singleton mantém vivo o banco nomeado em memória, enquanto o DbContext é Scoped. Para criar outra migration: `dotnet ef migrations add Nome --project RangoJa.Infrastructure --startup-project RangoJa.App --context RangoJaDbContext --output-dir Persistence/Migrations`. Para remover uma migration ainda não aplicada, usar `dotnet ef migrations remove` com os mesmos projetos e contexto.

## Seeds e dados de demonstração
Os scripts são EmbeddedResource; DatabaseInitializer ordena nomes e executa todos numa transação após as migrations. HealthTestSeed é preservado. S001_ReferenceData insere dados de referência; S002_Demonstration, vínculos, restaurantes e cardápios; S003_Permissions, permissões e vínculos; S004_Recipes, ingredientes, receitas e categorias adicionais. A rotina SeedDemonstrationUsers é chamada antes de S002 e usa PasswordHasher<User>, sem inserir senha em texto puro no banco.

Quantidades medidas no diagnóstico temporário, após migrations e seeds:

| Tabela | Quantidade |
|---|---:|
| Addresses | 10 |
| AntiFraudAnalyses | 0 |
| Categories | 13 |
| Cities | 2 |
| Countries | 1 |
| Coupons | 4 |
| Deliveries | 0 |
| FreightCharges | 8 |
| GlobalConfigurations | 1 |
| OrderItemComponents | 0 |
| OrderItems | 0 |
| OrderStatuses | 6 |
| Orders | 0 |
| PaymentProviders | 3 |
| PaymentReceipts | 0 |
| Payments | 0 |
| PermissionRoles | 124 |
| Permissions | 66 |
| Phones | 10 |
| RecipeItems | 24 |
| RestaurantAddresses | 3 |
| RestaurantCategories | 9 |
| RestaurantEmployees | 3 |
| RestaurantInventory | 12 |
| RestaurantMenuItems | 48 |
| RestaurantMenus | 6 |
| RestaurantOwners | 3 |
| RestaurantPhones | 3 |
| Restaurants | 3 |
| Roles | 7 |
| SalesChannels | 3 |
| States | 27 |
| UserAddresses | 7 |
| UserConfigurations | 7 |
| UserPhones | 7 |
| UserRoles | 7 |
| UserTokens | 0 |
| Users | 7 |

HealthTest possui um registro adicional. As localidades usam códigos IBGE 4206900 (Ibirama) e 4214805 (Rio do Sul). Três restaurantes possuem dois cardápios cada; apenas um ativo por restaurante. Seus ingredientes possuem estoque compartilhado entre cardápios. Os nomes e endereços são fictícios; não há coordenadas. As receitas são exemplos simplificados, não fichas técnicas verificadas.

## Credenciais acadêmicas
A senha de todos os sete usuários é `123456`. Essas credenciais são exclusivamente acadêmicas e inadequadas para produção.

| Nome | Email | Role |
|---|---|---|
| Administrator | admin@rangoja.example | ADMIN |
| Developer | dev@rangoja.example | DEV |
| Client | client@rangoja.example | CLIENT |
| Restaurant Owner | owner@rangoja.example | RESTAURANTOWNER |
| Restaurant Employee | employee@rangoja.example | RESTAURANTEMPLOYEE |
| Delivery Boy | delivery@rangoja.example | DELIVERYBOY |
| Technical Support | support@rangoja.example | TECHSUPPORT |

## Matriz de permissões
A matriz executável completa, com 66 códigos e 124 vínculos, está em `S003_Permissions.sql`. ADMIN recebe todas as permissões de demonstração; DEV e TECHSUPPORT recebem subconjuntos de consulta; CLIENT recebe catálogo, perfil e pedidos; RESTAURANTOWNER recebe gestão de cardápio e estoque; RESTAURANTEMPLOYEE recebe consulta e operação limitada; DELIVERYBOY recebe consulta e atualização de entregas. Não há autorização nem validação de propriedade, portanto essa matriz não protege recursos.

## HealthTest e validações
A migration, seed, controller, service, repository e contratos existentes foram preservados. Foi executado restore e build da solution, com zero erros e avisos. A API iniciou, aplicou migrations e seeds, e os três endpoints de health foram exercitados. Diagnóstico temporário executado no mesmo processo do SQLite confirmou zero linhas em PRAGMA foreign_key_check, sete hashes válidos, bloqueio de uma segunda configuração global vigente, de um segundo menu ativo por restaurante e de vínculo UserRole duplicado. Verificou exclusão lógica, restauração e exclusão física de Category. O projeto temporário foi removido.

## Limitações e trabalho restante
A tarefa ainda requer revisão de cobertura dos requests e das validações estruturais, verificação exaustiva de todas as combinações de integridade e idempotência dos seeds. As receitas de demonstração são simplificadas. SQLite não impõe os comprimentos máximos por si só; eles são metadados do modelo. A documentação ainda precisa ser ampliada e colocada na raiz Git, fora da área de escrita autorizada.

Continuam fora do escopo services e controllers definitivos, CRUD HTTP, tratamento de exceções, JWT, autorização, recuperação de senha, transações de negócio, Singleton de configurações e identificadores, Factory Method, Abstract Factory, Builder, Adapter, Facade, Decorator, Strategy, Template Method, Observer e Command. Também faltam regras de concorrência em pagamentos e reservas, recuperação de reservas, preservação histórica de nomes e endereços, ciclos em receitas, consistência estoque/restaurante, cupons progressivos, carrinho, histórico de comandos, fila de cozinha e notificações.

## Uso de inteligência artificial
A estrutura repetitiva de entidades, enums, configurações, contratos, repositories, interfaces, migrations, auditoria, exclusão lógica, seeds e documentação recebeu auxílio do Codex. Nenhum dos padrões GoF ou regra de negócio definitiva foi implementado nesta tarefa.

## Diagrama de relacionamentos

```mermaid
erDiagram
    City ||--o{ Address : "CityId"
    State ||--o{ City : "StateId"
    Order ||--o| Delivery : "OrderId"
    User ||--o{ Delivery : "DeliveryBoyId"
    FreightCharge ||--o{ Delivery : "FreightChargeId"
    Address ||--o{ Delivery : "OriginAddressId"
    Address ||--o{ Delivery : "DestinationAddressId"
    User ||--o{ Order : "UserId"
    Restaurant ||--o{ Order : "RestaurantId"
    SalesChannel ||--o{ Order : "SalesChannelId"
    OrderStatus ||--o{ Order : "OrderStatusId"
    OrderItem ||--o{ OrderItemComponent : "OrderItemId"
    RestaurantMenuItem ||--o{ OrderItemComponent : "RestaurantMenuItemId"
    Order ||--o{ OrderItem : "OrderId"
    RestaurantMenuItem ||--o{ OrderItem : "RestaurantMenuItemId"
    Order ||--o| Payment : "OrderId"
    PaymentProvider ||--o{ Payment : "PaymentProviderId"
    AntiFraudAnalysis ||--o| Payment : "AntiFraudAnalysisId"
    PaymentReceipt ||--o| Payment : "PaymentReceiptId"
    Role ||--o{ PermissionRole : "RoleId"
    Permission ||--o{ PermissionRole : "PermissionId"
    RestaurantMenuItem ||--o{ RecipeItem : "MenuItemId"
    RestaurantMenuItem ||--o{ RecipeItem : "IngredientItemId"
    Restaurant ||--o{ RestaurantAddress : "RestaurantId"
    Address ||--o{ RestaurantAddress : "AddressId"
    Restaurant ||--o{ RestaurantCategory : "RestaurantId"
    Category ||--o{ RestaurantCategory : "CategoryId"
    Restaurant ||--o{ RestaurantEmployee : "RestaurantId"
    User ||--o{ RestaurantEmployee : "UserId"
    Restaurant ||--o{ RestaurantInventory : "RestaurantId"
    Restaurant ||--o{ RestaurantMenu : "RestaurantId"
    RestaurantMenu ||--o{ RestaurantMenuItem : "RestaurantMenuId"
    Category ||--o{ RestaurantMenuItem : "CategoryId"
    RestaurantInventory ||--o{ RestaurantMenuItem : "InventoryId"
    Restaurant ||--o{ RestaurantOwner : "RestaurantId"
    User ||--o{ RestaurantOwner : "UserId"
    Restaurant ||--o{ RestaurantPhone : "RestaurantId"
    Phone ||--o{ RestaurantPhone : "PhoneId"
    Country ||--o{ State : "CountryId"
    User ||--o{ UserAddress : "UserId"
    Address ||--o{ UserAddress : "AddressId"
    User ||--o{ UserConfiguration : "UserId"
    User ||--o{ UserPhone : "UserId"
    Phone ||--o{ UserPhone : "PhoneId"
    User ||--o{ UserRole : "UserId"
    Role ||--o{ UserRole : "RoleId"
    User ||--o{ UserToken : "UserId"
```

As FKs opcionais estão detalhadas nas configurações e na migration; o diagrama resume as associações.

## Inventário de arquivos desta implementação

Os arquivos marcados como alterados são existentes; as alterações anteriores do usuário em InfrastructureExtensions foram preservadas.

| Caminho relativo a src/backend | Projeto | Componente e finalidade | Estado |
|---|---|---|---|
| `RangoJa.Contracts/RangoJa.Contracts.csproj` | RangoJa.Contracts | RangoJa.Contracts.csproj: Referências do projeto | Alterado |
| `RangoJa.Infrastructure/Persistence/Database/DatabaseInitializer.cs` | RangoJa.Infrastructure | DatabaseInitializer.cs: Integração da infraestrutura ou documentação | Alterado |
| `RangoJa.Infrastructure/Persistence/Database/RangoJaDbContext.cs` | RangoJa.Infrastructure | RangoJaDbContext.cs: Integração da infraestrutura ou documentação | Alterado |
| `RangoJa.Infrastructure/Persistence/Migrations/RangoJaDbContextModelSnapshot.cs` | RangoJa.Infrastructure | RangoJaDbContextModelSnapshot.cs: Migration ou snapshot do EF Core | Alterado |
| `RangoJa.Infrastructure/RangoJa.Infrastructure.csproj` | RangoJa.Infrastructure | RangoJa.Infrastructure.csproj: Referências do projeto | Alterado |
| `IMPLEMENTATION_REPORT.md` | Documentação | IMPLEMENTATION_REPORT.md: Integração da infraestrutura ou documentação | Criado |
| `RangoJa.Contracts/Requests/CreateAddressRequest.cs` | RangoJa.Contracts | CreateAddressRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateCategoryRequest.cs` | RangoJa.Contracts | CreateCategoryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateCityRequest.cs` | RangoJa.Contracts | CreateCityRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateCountryRequest.cs` | RangoJa.Contracts | CreateCountryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateCouponRequest.cs` | RangoJa.Contracts | CreateCouponRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateFreightChargeRequest.cs` | RangoJa.Contracts | CreateFreightChargeRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateGlobalConfigurationRequest.cs` | RangoJa.Contracts | CreateGlobalConfigurationRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateOrderStatusRequest.cs` | RangoJa.Contracts | CreateOrderStatusRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreatePaymentProviderRequest.cs` | RangoJa.Contracts | CreatePaymentProviderRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreatePermissionRequest.cs` | RangoJa.Contracts | CreatePermissionRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreatePhoneRequest.cs` | RangoJa.Contracts | CreatePhoneRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRecipeItemRequest.cs` | RangoJa.Contracts | CreateRecipeItemRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRestaurantInventoryRequest.cs` | RangoJa.Contracts | CreateRestaurantInventoryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRestaurantMenuItemRequest.cs` | RangoJa.Contracts | CreateRestaurantMenuItemRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRestaurantMenuRequest.cs` | RangoJa.Contracts | CreateRestaurantMenuRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRestaurantRequest.cs` | RangoJa.Contracts | CreateRestaurantRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateRoleRequest.cs` | RangoJa.Contracts | CreateRoleRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateSalesChannelRequest.cs` | RangoJa.Contracts | CreateSalesChannelRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateStateRequest.cs` | RangoJa.Contracts | CreateStateRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/CreateUserConfigurationRequest.cs` | RangoJa.Contracts | CreateUserConfigurationRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateAddressRequest.cs` | RangoJa.Contracts | UpdateAddressRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateCategoryRequest.cs` | RangoJa.Contracts | UpdateCategoryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateCityRequest.cs` | RangoJa.Contracts | UpdateCityRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateCountryRequest.cs` | RangoJa.Contracts | UpdateCountryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateCouponRequest.cs` | RangoJa.Contracts | UpdateCouponRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateFreightChargeRequest.cs` | RangoJa.Contracts | UpdateFreightChargeRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateGlobalConfigurationRequest.cs` | RangoJa.Contracts | UpdateGlobalConfigurationRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateOrderStatusRequest.cs` | RangoJa.Contracts | UpdateOrderStatusRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdatePaymentProviderRequest.cs` | RangoJa.Contracts | UpdatePaymentProviderRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdatePermissionRequest.cs` | RangoJa.Contracts | UpdatePermissionRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdatePhoneRequest.cs` | RangoJa.Contracts | UpdatePhoneRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRecipeItemRequest.cs` | RangoJa.Contracts | UpdateRecipeItemRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRestaurantInventoryRequest.cs` | RangoJa.Contracts | UpdateRestaurantInventoryRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRestaurantMenuItemRequest.cs` | RangoJa.Contracts | UpdateRestaurantMenuItemRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRestaurantMenuRequest.cs` | RangoJa.Contracts | UpdateRestaurantMenuRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRestaurantRequest.cs` | RangoJa.Contracts | UpdateRestaurantRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateRoleRequest.cs` | RangoJa.Contracts | UpdateRoleRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateSalesChannelRequest.cs` | RangoJa.Contracts | UpdateSalesChannelRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateStateRequest.cs` | RangoJa.Contracts | UpdateStateRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Requests/UpdateUserConfigurationRequest.cs` | RangoJa.Contracts | UpdateUserConfigurationRequest.cs: Contrato de entrada e validação estrutural | Criado |
| `RangoJa.Contracts/Responses/AddressResponse.cs` | RangoJa.Contracts | AddressResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/AntiFraudAnalysisResponse.cs` | RangoJa.Contracts | AntiFraudAnalysisResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/CategoryResponse.cs` | RangoJa.Contracts | CategoryResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/CityResponse.cs` | RangoJa.Contracts | CityResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/CountryResponse.cs` | RangoJa.Contracts | CountryResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/CouponResponse.cs` | RangoJa.Contracts | CouponResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/DeliveryResponse.cs` | RangoJa.Contracts | DeliveryResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/FreightChargeResponse.cs` | RangoJa.Contracts | FreightChargeResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/GlobalConfigurationResponse.cs` | RangoJa.Contracts | GlobalConfigurationResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/OrderItemComponentResponse.cs` | RangoJa.Contracts | OrderItemComponentResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/OrderItemResponse.cs` | RangoJa.Contracts | OrderItemResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/OrderResponse.cs` | RangoJa.Contracts | OrderResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/OrderStatusResponse.cs` | RangoJa.Contracts | OrderStatusResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PaymentProviderResponse.cs` | RangoJa.Contracts | PaymentProviderResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PaymentReceiptResponse.cs` | RangoJa.Contracts | PaymentReceiptResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PaymentResponse.cs` | RangoJa.Contracts | PaymentResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PermissionResponse.cs` | RangoJa.Contracts | PermissionResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PermissionRoleResponse.cs` | RangoJa.Contracts | PermissionRoleResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/PhoneResponse.cs` | RangoJa.Contracts | PhoneResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RecipeItemResponse.cs` | RangoJa.Contracts | RecipeItemResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantAddressResponse.cs` | RangoJa.Contracts | RestaurantAddressResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantCategoryResponse.cs` | RangoJa.Contracts | RestaurantCategoryResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantEmployeeResponse.cs` | RangoJa.Contracts | RestaurantEmployeeResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantInventoryResponse.cs` | RangoJa.Contracts | RestaurantInventoryResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantMenuItemResponse.cs` | RangoJa.Contracts | RestaurantMenuItemResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantMenuResponse.cs` | RangoJa.Contracts | RestaurantMenuResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantOwnerResponse.cs` | RangoJa.Contracts | RestaurantOwnerResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantPhoneResponse.cs` | RangoJa.Contracts | RestaurantPhoneResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RestaurantResponse.cs` | RangoJa.Contracts | RestaurantResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/RoleResponse.cs` | RangoJa.Contracts | RoleResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/SalesChannelResponse.cs` | RangoJa.Contracts | SalesChannelResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/StateResponse.cs` | RangoJa.Contracts | StateResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserAddressResponse.cs` | RangoJa.Contracts | UserAddressResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserConfigurationResponse.cs` | RangoJa.Contracts | UserConfigurationResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserPhoneResponse.cs` | RangoJa.Contracts | UserPhoneResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserResponse.cs` | RangoJa.Contracts | UserResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserRoleResponse.cs` | RangoJa.Contracts | UserRoleResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Contracts/Responses/UserTokenResponse.cs` | RangoJa.Contracts | UserTokenResponse.cs: Contrato de resposta sem hashes | Criado |
| `RangoJa.Core/Interfaces/Repositories/IAddressRepository.cs` | RangoJa.Core | IAddressRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IAntiFraudAnalysisRepository.cs` | RangoJa.Core | IAntiFraudAnalysisRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/ICategoryRepository.cs` | RangoJa.Core | ICategoryRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/ICityRepository.cs` | RangoJa.Core | ICityRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/ICountryRepository.cs` | RangoJa.Core | ICountryRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/ICouponRepository.cs` | RangoJa.Core | ICouponRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IDeliveryRepository.cs` | RangoJa.Core | IDeliveryRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IFreightChargeRepository.cs` | RangoJa.Core | IFreightChargeRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IGlobalConfigurationRepository.cs` | RangoJa.Core | IGlobalConfigurationRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IOrderItemComponentRepository.cs` | RangoJa.Core | IOrderItemComponentRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IOrderItemRepository.cs` | RangoJa.Core | IOrderItemRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IOrderRepository.cs` | RangoJa.Core | IOrderRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IOrderStatusRepository.cs` | RangoJa.Core | IOrderStatusRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPaymentProviderRepository.cs` | RangoJa.Core | IPaymentProviderRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPaymentReceiptRepository.cs` | RangoJa.Core | IPaymentReceiptRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPaymentRepository.cs` | RangoJa.Core | IPaymentRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPermissionRepository.cs` | RangoJa.Core | IPermissionRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPermissionRoleRepository.cs` | RangoJa.Core | IPermissionRoleRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IPhoneRepository.cs` | RangoJa.Core | IPhoneRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRecipeItemRepository.cs` | RangoJa.Core | IRecipeItemRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRepository.cs` | RangoJa.Core | IRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantAddressRepository.cs` | RangoJa.Core | IRestaurantAddressRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantCategoryRepository.cs` | RangoJa.Core | IRestaurantCategoryRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantEmployeeRepository.cs` | RangoJa.Core | IRestaurantEmployeeRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantInventoryRepository.cs` | RangoJa.Core | IRestaurantInventoryRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantMenuItemRepository.cs` | RangoJa.Core | IRestaurantMenuItemRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantMenuRepository.cs` | RangoJa.Core | IRestaurantMenuRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantOwnerRepository.cs` | RangoJa.Core | IRestaurantOwnerRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantPhoneRepository.cs` | RangoJa.Core | IRestaurantPhoneRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRestaurantRepository.cs` | RangoJa.Core | IRestaurantRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IRoleRepository.cs` | RangoJa.Core | IRoleRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/ISalesChannelRepository.cs` | RangoJa.Core | ISalesChannelRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IStateRepository.cs` | RangoJa.Core | IStateRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserAddressRepository.cs` | RangoJa.Core | IUserAddressRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserConfigurationRepository.cs` | RangoJa.Core | IUserConfigurationRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserPhoneRepository.cs` | RangoJa.Core | IUserPhoneRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserRepository.cs` | RangoJa.Core | IUserRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserRoleRepository.cs` | RangoJa.Core | IUserRoleRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Core/Interfaces/Repositories/IUserTokenRepository.cs` | RangoJa.Core | IUserTokenRepository.cs: Interface estrutural de repository | Criado |
| `RangoJa.Domain/Entities/Address.cs` | RangoJa.Domain | Address.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/AntiFraudAnalysis.cs` | RangoJa.Domain | AntiFraudAnalysis.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Base/BaseEntity.cs` | RangoJa.Domain | BaseEntity.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Category.cs` | RangoJa.Domain | Category.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/City.cs` | RangoJa.Domain | City.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Country.cs` | RangoJa.Domain | Country.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Coupon.cs` | RangoJa.Domain | Coupon.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Delivery.cs` | RangoJa.Domain | Delivery.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/FreightCharge.cs` | RangoJa.Domain | FreightCharge.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/GlobalConfiguration.cs` | RangoJa.Domain | GlobalConfiguration.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Navigations.cs` | RangoJa.Domain | Navigations.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Order.cs` | RangoJa.Domain | Order.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/OrderItem.cs` | RangoJa.Domain | OrderItem.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/OrderItemComponent.cs` | RangoJa.Domain | OrderItemComponent.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/OrderStatus.cs` | RangoJa.Domain | OrderStatus.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Payment.cs` | RangoJa.Domain | Payment.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/PaymentProvider.cs` | RangoJa.Domain | PaymentProvider.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/PaymentReceipt.cs` | RangoJa.Domain | PaymentReceipt.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Permission.cs` | RangoJa.Domain | Permission.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/PermissionRole.cs` | RangoJa.Domain | PermissionRole.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Phone.cs` | RangoJa.Domain | Phone.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RecipeItem.cs` | RangoJa.Domain | RecipeItem.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Restaurant.cs` | RangoJa.Domain | Restaurant.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantAddress.cs` | RangoJa.Domain | RestaurantAddress.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantCategory.cs` | RangoJa.Domain | RestaurantCategory.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantEmployee.cs` | RangoJa.Domain | RestaurantEmployee.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantInventory.cs` | RangoJa.Domain | RestaurantInventory.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantMenu.cs` | RangoJa.Domain | RestaurantMenu.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantMenuItem.cs` | RangoJa.Domain | RestaurantMenuItem.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantOwner.cs` | RangoJa.Domain | RestaurantOwner.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/RestaurantPhone.cs` | RangoJa.Domain | RestaurantPhone.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/Role.cs` | RangoJa.Domain | Role.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/SalesChannel.cs` | RangoJa.Domain | SalesChannel.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/State.cs` | RangoJa.Domain | State.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/User.cs` | RangoJa.Domain | User.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/UserAddress.cs` | RangoJa.Domain | UserAddress.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/UserConfiguration.cs` | RangoJa.Domain | UserConfiguration.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/UserPhone.cs` | RangoJa.Domain | UserPhone.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/UserRole.cs` | RangoJa.Domain | UserRole.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Entities/UserToken.cs` | RangoJa.Domain | UserToken.cs: Entidade ou navegações do domínio | Criado |
| `RangoJa.Domain/Enums/AntiFraudResult.cs` | RangoJa.Domain | AntiFraudResult.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/CustomizationType.cs` | RangoJa.Domain | CustomizationType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/DeliveryStatus.cs` | RangoJa.Domain | DeliveryStatus.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/DeliveryType.cs` | RangoJa.Domain | DeliveryType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/DiscountType.cs` | RangoJa.Domain | DiscountType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/MeasurementUnit.cs` | RangoJa.Domain | MeasurementUnit.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/MenuItemType.cs` | RangoJa.Domain | MenuItemType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/MenuStatus.cs` | RangoJa.Domain | MenuStatus.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/PaymentStatus.cs` | RangoJa.Domain | PaymentStatus.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/PhoneType.cs` | RangoJa.Domain | PhoneType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/RestaurantStatus.cs` | RangoJa.Domain | RestaurantStatus.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/TokenType.cs` | RangoJa.Domain | TokenType.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Domain/Enums/UserStatus.cs` | RangoJa.Domain | UserStatus.cs: Enum persistido com valores explícitos | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/AddressConfiguration.cs` | RangoJa.Infrastructure | AddressConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/AntiFraudAnalysisConfiguration.cs` | RangoJa.Infrastructure | AntiFraudAnalysisConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/CategoryConfiguration.cs` | RangoJa.Infrastructure | CategoryConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/CityConfiguration.cs` | RangoJa.Infrastructure | CityConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/CountryConfiguration.cs` | RangoJa.Infrastructure | CountryConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/CouponConfiguration.cs` | RangoJa.Infrastructure | CouponConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/DeliveryConfiguration.cs` | RangoJa.Infrastructure | DeliveryConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/FreightChargeConfiguration.cs` | RangoJa.Infrastructure | FreightChargeConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/GlobalConfigurationConfiguration.cs` | RangoJa.Infrastructure | GlobalConfigurationConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/OrderConfiguration.cs` | RangoJa.Infrastructure | OrderConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/OrderItemComponentConfiguration.cs` | RangoJa.Infrastructure | OrderItemComponentConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/OrderItemConfiguration.cs` | RangoJa.Infrastructure | OrderItemConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/OrderStatusConfiguration.cs` | RangoJa.Infrastructure | OrderStatusConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PaymentConfiguration.cs` | RangoJa.Infrastructure | PaymentConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PaymentProviderConfiguration.cs` | RangoJa.Infrastructure | PaymentProviderConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PaymentReceiptConfiguration.cs` | RangoJa.Infrastructure | PaymentReceiptConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PermissionConfiguration.cs` | RangoJa.Infrastructure | PermissionConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PermissionRoleConfiguration.cs` | RangoJa.Infrastructure | PermissionRoleConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/PhoneConfiguration.cs` | RangoJa.Infrastructure | PhoneConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RecipeItemConfiguration.cs` | RangoJa.Infrastructure | RecipeItemConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantAddressConfiguration.cs` | RangoJa.Infrastructure | RestaurantAddressConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantCategoryConfiguration.cs` | RangoJa.Infrastructure | RestaurantCategoryConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantConfiguration.cs` | RangoJa.Infrastructure | RestaurantConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantEmployeeConfiguration.cs` | RangoJa.Infrastructure | RestaurantEmployeeConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantInventoryConfiguration.cs` | RangoJa.Infrastructure | RestaurantInventoryConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantMenuConfiguration.cs` | RangoJa.Infrastructure | RestaurantMenuConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantMenuItemConfiguration.cs` | RangoJa.Infrastructure | RestaurantMenuItemConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantOwnerConfiguration.cs` | RangoJa.Infrastructure | RestaurantOwnerConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RestaurantPhoneConfiguration.cs` | RangoJa.Infrastructure | RestaurantPhoneConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/RoleConfiguration.cs` | RangoJa.Infrastructure | RoleConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/SalesChannelConfiguration.cs` | RangoJa.Infrastructure | SalesChannelConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/StateConfiguration.cs` | RangoJa.Infrastructure | StateConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserAddressConfiguration.cs` | RangoJa.Infrastructure | UserAddressConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserConfiguration.cs` | RangoJa.Infrastructure | UserConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserConfigurationConfiguration.cs` | RangoJa.Infrastructure | UserConfigurationConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserPhoneConfiguration.cs` | RangoJa.Infrastructure | UserPhoneConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserRoleConfiguration.cs` | RangoJa.Infrastructure | UserRoleConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Configurations/UserTokenConfiguration.cs` | RangoJa.Infrastructure | UserTokenConfiguration.cs: Mapeamento Fluent API | Criado |
| `RangoJa.Infrastructure/Persistence/Migrations/20261214010752_InitialDomainModel.Designer.cs` | RangoJa.Infrastructure | 20261214010752_InitialDomainModel.Designer.cs: Migration ou snapshot do EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Migrations/20261214010752_InitialDomainModel.cs` | RangoJa.Infrastructure | 20261214010752_InitialDomainModel.cs: Migration ou snapshot do EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/AddressRepository.cs` | RangoJa.Infrastructure | AddressRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/AntiFraudAnalysisRepository.cs` | RangoJa.Infrastructure | AntiFraudAnalysisRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/CategoryRepository.cs` | RangoJa.Infrastructure | CategoryRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/CityRepository.cs` | RangoJa.Infrastructure | CityRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/CountryRepository.cs` | RangoJa.Infrastructure | CountryRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/CouponRepository.cs` | RangoJa.Infrastructure | CouponRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/DeliveryRepository.cs` | RangoJa.Infrastructure | DeliveryRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/FreightChargeRepository.cs` | RangoJa.Infrastructure | FreightChargeRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/GlobalConfigurationRepository.cs` | RangoJa.Infrastructure | GlobalConfigurationRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/OrderItemComponentRepository.cs` | RangoJa.Infrastructure | OrderItemComponentRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/OrderItemRepository.cs` | RangoJa.Infrastructure | OrderItemRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/OrderRepository.cs` | RangoJa.Infrastructure | OrderRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/OrderStatusRepository.cs` | RangoJa.Infrastructure | OrderStatusRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PaymentProviderRepository.cs` | RangoJa.Infrastructure | PaymentProviderRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PaymentReceiptRepository.cs` | RangoJa.Infrastructure | PaymentReceiptRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PaymentRepository.cs` | RangoJa.Infrastructure | PaymentRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PermissionRepository.cs` | RangoJa.Infrastructure | PermissionRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PermissionRoleRepository.cs` | RangoJa.Infrastructure | PermissionRoleRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/PhoneRepository.cs` | RangoJa.Infrastructure | PhoneRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RecipeItemRepository.cs` | RangoJa.Infrastructure | RecipeItemRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/Repository.cs` | RangoJa.Infrastructure | Repository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantAddressRepository.cs` | RangoJa.Infrastructure | RestaurantAddressRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantCategoryRepository.cs` | RangoJa.Infrastructure | RestaurantCategoryRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantEmployeeRepository.cs` | RangoJa.Infrastructure | RestaurantEmployeeRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantInventoryRepository.cs` | RangoJa.Infrastructure | RestaurantInventoryRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantMenuItemRepository.cs` | RangoJa.Infrastructure | RestaurantMenuItemRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantMenuRepository.cs` | RangoJa.Infrastructure | RestaurantMenuRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantOwnerRepository.cs` | RangoJa.Infrastructure | RestaurantOwnerRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantPhoneRepository.cs` | RangoJa.Infrastructure | RestaurantPhoneRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RestaurantRepository.cs` | RangoJa.Infrastructure | RestaurantRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/RoleRepository.cs` | RangoJa.Infrastructure | RoleRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/SalesChannelRepository.cs` | RangoJa.Infrastructure | SalesChannelRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/StateRepository.cs` | RangoJa.Infrastructure | StateRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserAddressRepository.cs` | RangoJa.Infrastructure | UserAddressRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserConfigurationRepository.cs` | RangoJa.Infrastructure | UserConfigurationRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserPhoneRepository.cs` | RangoJa.Infrastructure | UserPhoneRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserRepository.cs` | RangoJa.Infrastructure | UserRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserRoleRepository.cs` | RangoJa.Infrastructure | UserRoleRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Repositories/UserTokenRepository.cs` | RangoJa.Infrastructure | UserTokenRepository.cs: Persistência EF Core | Criado |
| `RangoJa.Infrastructure/Persistence/Seeds/S001_ReferenceData.sql` | RangoJa.Infrastructure | S001_ReferenceData.sql: População SQL inicial | Criado |
| `RangoJa.Infrastructure/Persistence/Seeds/S002_Demonstration.sql` | RangoJa.Infrastructure | S002_Demonstration.sql: População SQL inicial | Criado |
| `RangoJa.Infrastructure/Persistence/Seeds/S003_Permissions.sql` | RangoJa.Infrastructure | S003_Permissions.sql: População SQL inicial | Criado |
| `RangoJa.Infrastructure/Persistence/Seeds/S004_Recipes.sql` | RangoJa.Infrastructure | S004_Recipes.sql: População SQL inicial | Criado |

Arquivos anteriores não relacionados, incluindo README e docs fora de src/backend, não fazem parte deste inventário.

## Matriz detalhada por role

| Role | Permissões |
|---|---|
| ADMIN | `GLOBAL_CONFIG_VIEW`, `GLOBAL_CONFIG_UPDATE`, `PERMISSION_CREATE`, `PERMISSION_VIEW`, `PERMISSION_UPDATE`, `PERMISSION_DELETE`, `ROLE_CREATE`, `ROLE_VIEW`, `ROLE_UPDATE`, `ROLE_DELETE`, `USER_CREATE`, `USER_VIEW`, `USER_UPDATE`, `USER_DELETE`, `COUNTRY_CREATE`, `COUNTRY_VIEW`, `COUNTRY_UPDATE`, `COUNTRY_DELETE`, `STATE_CREATE`, `STATE_VIEW`, `STATE_UPDATE`, `STATE_DELETE`, `CITY_CREATE`, `CITY_VIEW`, `CITY_UPDATE`, `CITY_DELETE`, `ADDRESS_CREATE`, `ADDRESS_VIEW`, `ADDRESS_UPDATE`, `ADDRESS_DELETE`, `PHONE_CREATE`, `PHONE_VIEW`, `PHONE_UPDATE`, `PHONE_DELETE`, `RESTAURANT_CREATE`, `RESTAURANT_VIEW`, `RESTAURANT_UPDATE`, `RESTAURANT_DELETE`, `RESTAURANT_OWNER_MANAGE`, `RESTAURANT_EMPLOYEE_MANAGE`, `CATEGORY_CREATE`, `CATEGORY_VIEW`, `CATEGORY_UPDATE`, `CATEGORY_DELETE`, `MENU_CREATE`, `MENU_VIEW`, `MENU_UPDATE`, `MENU_DELETE`, `MENU_ITEM_CREATE`, `MENU_ITEM_VIEW`, `MENU_ITEM_UPDATE`, `MENU_ITEM_DELETE`, `RECIPE_MANAGE`, `INVENTORY_VIEW`, `INVENTORY_UPDATE`, `ORDER_CREATE`, `ORDER_VIEW`, `ORDER_CANCEL`, `ORDER_STATUS_UPDATE`, `PAYMENT_CREATE`, `PAYMENT_VIEW`, `DELIVERY_VIEW`, `DELIVERY_UPDATE`, `FREIGHT_MANAGE`, `PAYMENT_PROVIDER_MANAGE`, `COUPON_MANAGE` |
| DEV | `GLOBAL_CONFIG_VIEW`, `PERMISSION_VIEW`, `ROLE_VIEW`, `COUNTRY_VIEW`, `STATE_VIEW`, `CITY_VIEW`, `RESTAURANT_VIEW`, `CATEGORY_VIEW`, `MENU_VIEW`, `MENU_ITEM_VIEW` |
| CLIENT | `USER_VIEW`, `USER_UPDATE`, `ADDRESS_CREATE`, `ADDRESS_VIEW`, `ADDRESS_UPDATE`, `ADDRESS_DELETE`, `PHONE_CREATE`, `PHONE_VIEW`, `PHONE_UPDATE`, `PHONE_DELETE`, `RESTAURANT_VIEW`, `CATEGORY_VIEW`, `MENU_VIEW`, `MENU_ITEM_VIEW`, `ORDER_CREATE`, `ORDER_VIEW`, `ORDER_CANCEL`, `PAYMENT_CREATE`, `PAYMENT_VIEW` |
| RESTAURANTOWNER | `RESTAURANT_VIEW`, `RESTAURANT_UPDATE`, `RESTAURANT_EMPLOYEE_MANAGE`, `CATEGORY_VIEW`, `MENU_CREATE`, `MENU_VIEW`, `MENU_UPDATE`, `MENU_DELETE`, `MENU_ITEM_CREATE`, `MENU_ITEM_VIEW`, `MENU_ITEM_UPDATE`, `MENU_ITEM_DELETE`, `RECIPE_MANAGE`, `INVENTORY_VIEW`, `INVENTORY_UPDATE`, `ORDER_VIEW`, `ORDER_STATUS_UPDATE` |
| RESTAURANTEMPLOYEE | `RESTAURANT_VIEW`, `MENU_VIEW`, `MENU_ITEM_VIEW`, `INVENTORY_VIEW`, `ORDER_VIEW`, `ORDER_STATUS_UPDATE` |
| DELIVERYBOY | `DELIVERY_VIEW`, `DELIVERY_UPDATE` |
| TECHSUPPORT | `USER_VIEW`, `RESTAURANT_VIEW`, `ORDER_VIEW`, `DELIVERY_VIEW` |




## Referência dos mapeamentos por entidade

Todas as entidades possuem a chave primária Id, gerada automaticamente, e os cinco campos herdados de BaseEntity. Os relacionamentos listados com HasOne usam DeleteBehavior.Restrict. Consulte os campos e tipos na seção Entidades.

### Address
- Tabela: `Addresses`; entidade: `RangoJa.Domain/Entities/Address.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/AddressConfiguration.cs`.
- FKs: `CityId`.
- Navegações: City (City); UserAddresses (coleção de UserAddress); RestaurantAddresses (coleção de RestaurantAddress); OriginDeliveries (coleção de Delivery); DestinationDeliveries (coleção de Delivery).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### AntiFraudAnalysis
- Tabela: `AntiFraudAnalyses`; entidade: `RangoJa.Domain/Entities/AntiFraudAnalysis.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/AntiFraudAnalysisConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Payment (Payment opcional).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### Category
- Tabela: `Categories`; entidade: `RangoJa.Domain/Entities/Category.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/CategoryConfiguration.cs`.
- FKs: nenhuma.
- Navegações: RestaurantCategories (coleção de RestaurantCategory); MenuItems (coleção de RestaurantMenuItem).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### City
- Tabela: `Cities`; entidade: `RangoJa.Domain/Entities/City.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/CityConfiguration.cs`.
- FKs: `StateId`.
- Navegações: State (State); Addresses (coleção de Address).
- Índices declarados: `x => x.IBGE).IsUnique(`.
- CHECKs: nenhum específico.

### Country
- Tabela: `Countries`; entidade: `RangoJa.Domain/Entities/Country.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/CountryConfiguration.cs`.
- FKs: nenhuma.
- Navegações: States (coleção de State).
- Índices declarados: `x => x.Acronym).IsUnique(`.
- CHECKs: nenhum específico.

### Coupon
- Tabela: `Coupons`; entidade: `RangoJa.Domain/Entities/Coupon.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/CouponConfiguration.cs`.
- FKs: nenhuma.
- Navegações: nenhuma.
- Índices declarados: `x => x.Code).IsUnique(`.
- CHECKs: `CK_Coupons_Amounts: CAST(DiscountValue AS REAL) >= 0 AND (MinimumOrderValue IS NULL OR CAST(MinimumOrderValue AS REAL) >= 0) AND (MaximumDiscountValue IS NULL OR CAST(MaximumDiscountValue AS REAL) >= 0)`.

### Delivery
- Tabela: `Deliveries`; entidade: `RangoJa.Domain/Entities/Delivery.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/DeliveryConfiguration.cs`.
- FKs: `OrderId`, `DeliveryBoyId`, `FreightChargeId`, `OriginAddressId`, `DestinationAddressId`.
- Navegações: Order (Order); DeliveryBoy (User opcional); FreightCharge (FreightCharge); OriginAddress (Address); DestinationAddress (Address).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_Deliveries_Values: CAST(FreightValue AS REAL) >= 0 AND (DistanceKm IS NULL OR CAST(DistanceKm AS REAL) >= 0) AND (EstimatedDeliveryMinutes IS NULL OR EstimatedDeliveryMinutes >= 0)`.

### FreightCharge
- Tabela: `FreightCharges`; entidade: `RangoJa.Domain/Entities/FreightCharge.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/FreightChargeConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Deliveries (coleção de Delivery).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_FreightCharges_1: CAST(BaseValue AS REAL) >= 0 AND CAST(DeliveryRadius AS REAL) >= 0`.

### GlobalConfiguration
- Tabela: `GlobalConfigurations`; entidade: `RangoJa.Domain/Entities/GlobalConfiguration.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/GlobalConfigurationConfiguration.cs`.
- FKs: nenhuma.
- Navegações: nenhuma.
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_GlobalConfigurations_1: CAST(ServiceTax AS REAL) >= 0`; `CK_GlobalConfigurations_2: CAST(MaxDeliveryRadius AS REAL) > 0`.

### Order
- Tabela: `Orders`; entidade: `RangoJa.Domain/Entities/Order.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/OrderConfiguration.cs`.
- FKs: `UserId`, `RestaurantId`, `SalesChannelId`, `OrderStatusId`.
- Navegações: User (User); Restaurant (Restaurant); SalesChannel (SalesChannel); OrderStatus (OrderStatus); Items (coleção de OrderItem); Delivery (Delivery opcional); Payment (Payment opcional).
- Índices declarados: `x => x.OrderUniqueIdentifier).IsUnique(`.
- CHECKs: `CK_Orders_Amounts: CAST(Subtotal AS REAL) >= 0 AND CAST(ServiceTax AS REAL) >= 0 AND CAST(ServiceAttendanceFee AS REAL) >= 0 AND CAST(DiscountValue AS REAL) >= 0 AND CAST(TotalPrice AS REAL) >= 0`.

### OrderItemComponent
- Tabela: `OrderItemComponents`; entidade: `RangoJa.Domain/Entities/OrderItemComponent.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/OrderItemComponentConfiguration.cs`.
- FKs: `OrderItemId`, `RestaurantMenuItemId`.
- Navegações: OrderItem (OrderItem); RestaurantMenuItem (RestaurantMenuItem).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_OrderItemComponents_1: CAST(Quantity AS REAL) > 0`; `CK_OrderItemComponents_2: CAST(UnitPrice AS REAL) >= 0 AND CAST(Subtotal AS REAL) >= 0`.

### OrderItem
- Tabela: `OrderItems`; entidade: `RangoJa.Domain/Entities/OrderItem.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/OrderItemConfiguration.cs`.
- FKs: `OrderId`, `RestaurantMenuItemId`.
- Navegações: Order (Order); RestaurantMenuItem (RestaurantMenuItem); Components (coleção de OrderItemComponent).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_OrderItems_1: Quantity > 0`; `CK_OrderItems_2: CAST(UnitPrice AS REAL) >= 0 AND CAST(Subtotal AS REAL) >= 0`.

### OrderStatus
- Tabela: `OrderStatuses`; entidade: `RangoJa.Domain/Entities/OrderStatus.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/OrderStatusConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Orders (coleção de Order).
- Índices declarados: `x => x.Name).IsUnique(`.
- CHECKs: nenhum específico.

### Payment
- Tabela: `Payments`; entidade: `RangoJa.Domain/Entities/Payment.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PaymentConfiguration.cs`.
- FKs: `OrderId`, `PaymentProviderId`, `AntiFraudAnalysisId`, `PaymentReceiptId`.
- Navegações: Order (Order); PaymentProvider (PaymentProvider); AntiFraudAnalysis (AntiFraudAnalysis opcional); PaymentReceipt (PaymentReceipt opcional).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_Payments_Value: CAST(Value AS REAL) >= 0`.

### PaymentProvider
- Tabela: `PaymentProviders`; entidade: `RangoJa.Domain/Entities/PaymentProvider.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PaymentProviderConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Payments (coleção de Payment).
- Índices declarados: `x => x.Name).IsUnique(`.
- CHECKs: nenhum específico.

### PaymentReceipt
- Tabela: `PaymentReceipts`; entidade: `RangoJa.Domain/Entities/PaymentReceipt.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PaymentReceiptConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Payment (Payment opcional).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### Permission
- Tabela: `Permissions`; entidade: `RangoJa.Domain/Entities/Permission.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PermissionConfiguration.cs`.
- FKs: nenhuma.
- Navegações: PermissionRoles (coleção de PermissionRole).
- Índices declarados: `x => x.Code).IsUnique(`.
- CHECKs: nenhum específico.

### PermissionRole
- Tabela: `PermissionRoles`; entidade: `RangoJa.Domain/Entities/PermissionRole.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PermissionRoleConfiguration.cs`.
- FKs: `RoleId`, `PermissionId`.
- Navegações: Role (Role); Permission (Permission).
- Índices declarados: `x => new { x.RoleId, x.PermissionId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### Phone
- Tabela: `Phones`; entidade: `RangoJa.Domain/Entities/Phone.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/PhoneConfiguration.cs`.
- FKs: nenhuma.
- Navegações: UserPhones (coleção de UserPhone); RestaurantPhones (coleção de RestaurantPhone).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### RecipeItem
- Tabela: `RecipeItems`; entidade: `RangoJa.Domain/Entities/RecipeItem.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RecipeItemConfiguration.cs`.
- FKs: `MenuItemId`, `IngredientItemId`.
- Navegações: MenuItem (RestaurantMenuItem); IngredientItem (RestaurantMenuItem).
- Índices declarados: `x => new { x.MenuItemId, x.IngredientItemId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: `CK_RecipeItems_1: CAST(Quantity AS REAL) > 0`; `CK_RecipeItems_2: MenuItemId <> IngredientItemId`.

### RestaurantAddress
- Tabela: `RestaurantAddresses`; entidade: `RangoJa.Domain/Entities/RestaurantAddress.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantAddressConfiguration.cs`.
- FKs: `RestaurantId`, `AddressId`.
- Navegações: Restaurant (Restaurant); Address (Address).
- Índices declarados: `x => new { x.RestaurantId, x.AddressId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### RestaurantCategory
- Tabela: `RestaurantCategories`; entidade: `RangoJa.Domain/Entities/RestaurantCategory.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantCategoryConfiguration.cs`.
- FKs: `RestaurantId`, `CategoryId`.
- Navegações: Restaurant (Restaurant); Category (Category).
- Índices declarados: `x => new { x.RestaurantId, x.CategoryId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### Restaurant
- Tabela: `Restaurants`; entidade: `RangoJa.Domain/Entities/Restaurant.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Owners (coleção de RestaurantOwner); Employees (coleção de RestaurantEmployee); RestaurantAddresses (coleção de RestaurantAddress); RestaurantPhones (coleção de RestaurantPhone); RestaurantCategories (coleção de RestaurantCategory); Menus (coleção de RestaurantMenu); Inventory (coleção de RestaurantInventory); Orders (coleção de Order).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: nenhum específico.

### RestaurantEmployee
- Tabela: `RestaurantEmployees`; entidade: `RangoJa.Domain/Entities/RestaurantEmployee.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantEmployeeConfiguration.cs`.
- FKs: `RestaurantId`, `UserId`.
- Navegações: Restaurant (Restaurant); User (User).
- Índices declarados: `x => new { x.RestaurantId, x.UserId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### RestaurantInventory
- Tabela: `RestaurantInventory`; entidade: `RangoJa.Domain/Entities/RestaurantInventory.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantInventoryConfiguration.cs`.
- FKs: `RestaurantId`.
- Navegações: Restaurant (Restaurant); MenuItems (coleção de RestaurantMenuItem).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_RestaurantInventory_1: CAST(CurrentQuantity AS REAL) >= 0 AND CAST(MinimumQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) <= CAST(CurrentQuantity AS REAL)`.

### RestaurantMenu
- Tabela: `RestaurantMenus`; entidade: `RangoJa.Domain/Entities/RestaurantMenu.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantMenuConfiguration.cs`.
- FKs: `RestaurantId`.
- Navegações: Restaurant (Restaurant); Items (coleção de RestaurantMenuItem).
- Índices declarados: `x => x.RestaurantId).IsUnique().HasFilter("\"DeletedAt\" IS NULL AND \"MenuStatus\" = 1"`.
- CHECKs: nenhum específico.

### RestaurantMenuItem
- Tabela: `RestaurantMenuItems`; entidade: `RangoJa.Domain/Entities/RestaurantMenuItem.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantMenuItemConfiguration.cs`.
- FKs: `RestaurantMenuId`, `CategoryId`, `InventoryId`.
- Navegações: RestaurantMenu (RestaurantMenu); Category (Category); Inventory (RestaurantInventory opcional); RecipeIngredients (coleção de RecipeItem); IngredientInRecipes (coleção de RecipeItem); OrderItems (coleção de OrderItem); OrderItemComponents (coleção de OrderItemComponent).
- Índices declarados: os convencionais de FK e 1:1 gerados pelo EF.
- CHECKs: `CK_RestaurantMenuItems_1: CAST(Price AS REAL) >= 0`; `CK_RestaurantMenuItems_2: PreparationTimeMinutes >= 0`.

### RestaurantOwner
- Tabela: `RestaurantOwners`; entidade: `RangoJa.Domain/Entities/RestaurantOwner.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantOwnerConfiguration.cs`.
- FKs: `RestaurantId`, `UserId`.
- Navegações: Restaurant (Restaurant); User (User).
- Índices declarados: `x => new { x.RestaurantId, x.UserId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### RestaurantPhone
- Tabela: `RestaurantPhones`; entidade: `RangoJa.Domain/Entities/RestaurantPhone.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RestaurantPhoneConfiguration.cs`.
- FKs: `RestaurantId`, `PhoneId`.
- Navegações: Restaurant (Restaurant); Phone (Phone).
- Índices declarados: `x => new { x.RestaurantId, x.PhoneId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### Role
- Tabela: `Roles`; entidade: `RangoJa.Domain/Entities/Role.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/RoleConfiguration.cs`.
- FKs: nenhuma.
- Navegações: PermissionRoles (coleção de PermissionRole); UserRoles (coleção de UserRole).
- Índices declarados: `x => x.Name).IsUnique(`.
- CHECKs: nenhum específico.

### SalesChannel
- Tabela: `SalesChannels`; entidade: `RangoJa.Domain/Entities/SalesChannel.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/SalesChannelConfiguration.cs`.
- FKs: nenhuma.
- Navegações: Orders (coleção de Order).
- Índices declarados: `x => x.Name).IsUnique(`.
- CHECKs: nenhum específico.

### State
- Tabela: `States`; entidade: `RangoJa.Domain/Entities/State.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/StateConfiguration.cs`.
- FKs: `CountryId`.
- Navegações: Country (Country); Cities (coleção de City).
- Índices declarados: `x => new { x.CountryId, x.Acronym }).IsUnique(`.
- CHECKs: nenhum específico.

### UserAddress
- Tabela: `UserAddresses`; entidade: `RangoJa.Domain/Entities/UserAddress.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserAddressConfiguration.cs`.
- FKs: `UserId`, `AddressId`.
- Navegações: User (User); Address (Address).
- Índices declarados: `x => new { x.UserId, x.AddressId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### User
- Tabela: `Users`; entidade: `RangoJa.Domain/Entities/User.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserConfiguration.cs`.
- FKs: nenhuma.
- Navegações: UserRoles (coleção de UserRole); Configurations (coleção de UserConfiguration); Tokens (coleção de UserToken); UserAddresses (coleção de UserAddress); UserPhones (coleção de UserPhone); RestaurantOwners (coleção de RestaurantOwner); RestaurantEmployees (coleção de RestaurantEmployee); Orders (coleção de Order); Deliveries (coleção de Delivery).
- Índices declarados: `x => x.Email).IsUnique(`.
- CHECKs: nenhum específico.

### UserConfiguration
- Tabela: `UserConfigurations`; entidade: `RangoJa.Domain/Entities/UserConfiguration.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserConfigurationConfiguration.cs`.
- FKs: `UserId`.
- Navegações: User (User).
- Índices declarados: `x => new { x.UserId, x.Key }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### UserPhone
- Tabela: `UserPhones`; entidade: `RangoJa.Domain/Entities/UserPhone.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserPhoneConfiguration.cs`.
- FKs: `UserId`, `PhoneId`.
- Navegações: User (User); Phone (Phone).
- Índices declarados: `x => new { x.UserId, x.PhoneId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### UserRole
- Tabela: `UserRoles`; entidade: `RangoJa.Domain/Entities/UserRole.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserRoleConfiguration.cs`.
- FKs: `UserId`, `RoleId`.
- Navegações: User (User); Role (Role).
- Índices declarados: `x => new { x.UserId, x.RoleId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL"`.
- CHECKs: nenhum específico.

### UserToken
- Tabela: `UserTokens`; entidade: `RangoJa.Domain/Entities/UserToken.cs`; configuração: `RangoJa.Infrastructure/Persistence/Configurations/UserTokenConfiguration.cs`.
- FKs: `UserId`.
- Navegações: User (User).
- Índices declarados: `x => x.TokenHash).IsUnique(`.
- CHECKs: nenhum específico.

## Diagnóstico adicional

Após a revisão da migration, a inicialização foi executada duas vezes no mesmo banco em memória e todas as contagens permaneceram iguais. Foram verificadas as restrições de configuração global única, menu ativo, UserRole, e-mail sem distinção de maiúsculas ASCII, estoque reservado, quantidade de receita e autorreferência, além de PRAGMA foreign_key_check e hashes. O diagnóstico temporário foi removido.

O request CreateUserRequest contém senha para uma futura operação de cadastro; o futuro serviço deverá gerar o hash antes da persistência. Ele não implementa login, alteração ou recuperação de senha. Os requests de edição não aceitam senha, identificadores, auditoria nem campos financeiros calculados.


## Complemento do inventário de contratos

| Arquivo em src/backend/RangoJa.Contracts/Requests | Finalidade |
|---|---|
| `CreateUserRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `UpdateUserRequest.cs` | Contrato estrutural de alteração; validações DataAnnotations. |
| `CreatePermissionRoleRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateUserRoleRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateUserAddressRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateUserPhoneRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateRestaurantOwnerRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateRestaurantEmployeeRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateRestaurantAddressRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateRestaurantPhoneRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |
| `CreateRestaurantCategoryRequest.cs` | Contrato estrutural de inclusão; validações DataAnnotations. |

