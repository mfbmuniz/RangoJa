# Padrões de projeto — Entrega 1

Esta documentação descreve o **projeto previsto**, ainda não implementado, dos três padrões criacionais da E1 (RF03–RF05). Os caminhos abaixo são propostos, relativos a `src/backend/`; deverão ser atualizados para corresponder exatamente aos arquivos e classes reais antes da entrega. Os diagramas representam participantes e responsabilidades, não código existente.

## 1. Singleton — RF03

### Problema

A taxa de serviço fixa e o raio máximo de entrega precisam ser consistentes em toda a plataforma. Além disso, a geração de códigos `PED-000001`, `PED-000002` etc. deve ser coordenada entre requisições concorrentes.

### Solução proposta

Dois Singletons clássicos independentes: um para as configurações globais e outro para a geração de identificadores. Cada classe terá construtor privado, instância estática e método `GetInstance()`, com inicialização segura para threads. O contador receberá, antes de atender requisições, o maior identificador persistido, incluindo registros excluídos logicamente. O incremento será atômico; um índice único em `Orders.OrderUniqueIdentifier` será uma segunda proteção.

| Participante proposto | Caminho previsto | Responsabilidade |
|---|---|---|
| `IGlobalConfigurationProvider` | `RangoJa.Domain/Interfaces/IGlobalConfigurationProvider.cs` | Abstração para leitura das configurações |
| `GlobalConfigurationSingleton` | `RangoJa.Domain/Patterns/Singleton/GlobalConfigurationSingleton.cs` | Instância única e configuração em memória |
| `IOrderIdentifierGenerator` | `RangoJa.Domain/Interfaces/IOrderIdentifierGenerator.cs` | Abstração da geração de códigos |
| `OrderIdentifierGenerator` | `RangoJa.Domain/Patterns/Singleton/OrderIdentifierGenerator.cs` | Instância única e sequência thread-safe |
| `Program` | `RangoJa.App/Program.cs` | Inicializar dependências após migrations e seeds |

```mermaid
classDiagram
    class IGlobalConfigurationProvider {
        <<interface>>
        +GetConfiguration()
    }
    class GlobalConfigurationSingleton {
        -GlobalConfigurationSingleton()
        -instance$ GlobalConfigurationSingleton
        +GetInstance()$ GlobalConfigurationSingleton
        +GetConfiguration()
    }
    class IOrderIdentifierGenerator {
        <<interface>>
        +Generate() string
    }
    class OrderIdentifierGenerator {
        -OrderIdentifierGenerator()
        -instance$ OrderIdentifierGenerator
        -counter long
        +GetInstance()$ OrderIdentifierGenerator
        +Generate() string
    }
    class Program
    IGlobalConfigurationProvider <|.. GlobalConfigurationSingleton
    IOrderIdentifierGenerator <|.. OrderIdentifierGenerator
    Program ..> GlobalConfigurationSingleton : inicializa
    Program ..> OrderIdentifierGenerator : inicializa
```

### Alternativa descartada e riscos

O registro `AddSingleton()` isolado não atende à exigência acadêmica de Singleton clássico. Consultar o banco a cada geração ou espalhar contadores por serviços também foi descartado para este cenário de instância única. A solução traz estado global mutável, risco de dependências escondidas, concorrência e dificuldade de isolamento. Para mitigar, os consumidores receberão interfaces por injeção de dependência, sem chamar `GetInstance()` diretamente. O composition root será responsável pela inicialização, sem manter `DbContext` scoped dentro do Singleton. Mudanças de configuração deverão manter o banco e a memória consistentes.

A numeração pode ter lacunas se um pedido não for persistido. A exclusão física do maior código seguida de reinicialização pode permitir reutilização; a solução não garante unicidade histórica entre bancos descartados nem entre múltiplas instâncias da API. Esses limites são aceitos para o protótipo e exigiriam outro mecanismo em produção.

## 2. Factory Method — RF04

### Problema

Pedidos de aplicativo, balcão e telefone têm regras diferentes. Pedidos de balcão não possuem entrega e pedidos por telefone têm taxa de atendimento. A criação não deve exigir condicionais extensas em cada consumidor.

### Solução proposta

Um criador abstrato declara o método de criação. Cada criador concreto instancia o tipo de pedido apropriado ao canal. A seleção do criador ficará separada da criação, na composição ou em um mecanismo explícito de resolução. As variantes de domínio poderão ser convertidas para a entidade de persistência `Order` existente no modelo, mantendo uma tabela `Orders` com `SalesChannelId`.

| Participante proposto | Caminho previsto | Responsabilidade |
|---|---|---|
| `IOrder` | `RangoJa.Domain/Interfaces/IOrder.cs` | Contrato do produto |
| `OrderFactory` | `RangoJa.Domain/Patterns/FactoryMethod/OrderFactory.cs` | Criador abstrato |
| `ApplicationOrderFactory` | `RangoJa.Domain/Patterns/FactoryMethod/ApplicationOrderFactory.cs` | Cria pedido de aplicativo |
| `CounterOrderFactory` | `RangoJa.Domain/Patterns/FactoryMethod/CounterOrderFactory.cs` | Cria pedido de balcão |
| `TelephoneOrderFactory` | `RangoJa.Domain/Patterns/FactoryMethod/TelephoneOrderFactory.cs` | Cria pedido de telefone |
| `ApplicationOrder`, `CounterOrder`, `TelephoneOrder` | `RangoJa.Domain/Patterns/FactoryMethod/` (um arquivo por classe) | Produtos concretos e regras específicas |

```mermaid
classDiagram
    class IOrder {
        <<interface>>
    }
    class OrderFactory {
        <<abstract>>
        +CreateOrder()* IOrder
    }
    OrderFactory <|-- ApplicationOrderFactory
    OrderFactory <|-- CounterOrderFactory
    OrderFactory <|-- TelephoneOrderFactory
    IOrder <|.. ApplicationOrder
    IOrder <|.. CounterOrder
    IOrder <|.. TelephoneOrder
    ApplicationOrderFactory ..> ApplicationOrder : cria
    CounterOrderFactory ..> CounterOrder : cria
    TelephoneOrderFactory ..> TelephoneOrder : cria
```

### Alternativa descartada

Uma única fábrica estática ou um serviço com `switch` extenso para construir todos os pedidos. A solução escolhida isola a criação por canal e permite adicionar um novo criador com menor impacto nas classes existentes. A persistência não será responsável pela escolha do comportamento.

## 3. Abstract Factory — RF05

### Problema

Cada provedor de pagamento fornece uma família compatível de processador, validador antifraude e gerador de comprovante. O consumidor não deve misturar componentes de provedores diferentes nem depender de classes concretas.

### Solução proposta

Uma interface de fábrica abstrata cria os três tipos de produtos. Cada fábrica concreta fornece a família do seu provedor simulado. O serviço de pagamento recebe a fábrica selecionada e utiliza apenas os contratos dos produtos. A aprovação, a persistência e a autorização de entrega serão definidas na aplicação posteriormente.

| Participante proposto | Caminho previsto | Responsabilidade |
|---|---|---|
| `IPaymentProviderFactory` | `RangoJa.Domain/Patterns/AbstractFactory/IPaymentProviderFactory.cs` | Contrato de criação da família |
| `IPaymentProcessor` | `RangoJa.Domain/Patterns/AbstractFactory/IPaymentProcessor.cs` | Processamento do pagamento |
| `IAntiFraudValidator` | `RangoJa.Domain/Patterns/AbstractFactory/IAntiFraudValidator.cs` | Validação antifraude |
| `IPaymentReceiptGenerator` | `RangoJa.Domain/Patterns/AbstractFactory/IPaymentReceiptGenerator.cs` | Geração do comprovante |
| `PagFacilFactory`, `BancoDoValeFactory`, `RangoPayFactory` | `RangoJa.Domain/Patterns/AbstractFactory/` (um arquivo por classe) | Fábricas concretas |
| Produtos concretos de cada provedor | `RangoJa.Domain/Patterns/AbstractFactory/` (um arquivo por classe) | Implementações simuladas compatíveis |

```mermaid
classDiagram
    class IPaymentProviderFactory {
        <<interface>>
        +CreateProcessor() IPaymentProcessor
        +CreateAntiFraudValidator() IAntiFraudValidator
        +CreateReceiptGenerator() IPaymentReceiptGenerator
    }
    class IPaymentProcessor {
        <<interface>>
    }
    class IAntiFraudValidator {
        <<interface>>
    }
    class IPaymentReceiptGenerator {
        <<interface>>
    }
    IPaymentProviderFactory <|.. PagFacilFactory
    IPaymentProviderFactory <|.. BancoDoValeFactory
    IPaymentProviderFactory <|.. RangoPayFactory
    IPaymentProcessor <|.. PagFacilProcessor
    IAntiFraudValidator <|.. PagFacilAntiFraudValidator
    IPaymentReceiptGenerator <|.. PagFacilReceiptGenerator
    PagFacilFactory ..> PagFacilProcessor : cria
    PagFacilFactory ..> PagFacilAntiFraudValidator : cria
    PagFacilFactory ..> PagFacilReceiptGenerator : cria
    IPaymentProcessor <|.. BancoDoValeProcessor
    IAntiFraudValidator <|.. BancoDoValeAntiFraudValidator
    IPaymentReceiptGenerator <|.. BancoDoValeReceiptGenerator
    BancoDoValeFactory ..> BancoDoValeProcessor : cria
    BancoDoValeFactory ..> BancoDoValeAntiFraudValidator : cria
    BancoDoValeFactory ..> BancoDoValeReceiptGenerator : cria
    IPaymentProcessor <|.. RangoPayProcessor
    IAntiFraudValidator <|.. RangoPayAntiFraudValidator
    IPaymentReceiptGenerator <|.. RangoPayReceiptGenerator
    RangoPayFactory ..> RangoPayProcessor : cria
    RangoPayFactory ..> RangoPayAntiFraudValidator : cria
    RangoPayFactory ..> RangoPayReceiptGenerator : cria
```

### Alternativa descartada

Instanciar cada componente separadamente no serviço de pagamento ou selecionar três implementações através de condicionais independentes. Isso aumenta o acoplamento e permite combinações incompatíveis. A fábrica abstrata agrupa as decisões de criação em uma família coerente.

